using MediFast.Web.Filters;
using MediFast.Web.Models;
using MediFast.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MediFast.Web.Controllers;

[SessionAuthorize]
[SessionRole("Administrador")]
public class AdminCatalogosController(IMediFastApiClient api) : Controller
{
    #region Pantallas

    public async Task<IActionResult> Especialidades() =>
        View(await Pagina<AdminEspecialidadViewModel>("especialidades"));

    public async Task<IActionResult> Medicos()
    {
        var pagina = await Pagina<AdminMedicoViewModel>("medicos");
        pagina.Especialidades = await Lista<AdminEspecialidadViewModel>("especialidades");
        return View(pagina);
    }

    public async Task<IActionResult> Clinicas() => View(await Pagina<AdminClinicaViewModel>("clinicas"));

    public async Task<IActionResult> Servicios()
    {
        var pagina = await Pagina<AdminServicioViewModel>("servicios");
        pagina.Especialidades = await Lista<AdminEspecialidadViewModel>("especialidades");
        return View(pagina);
    }

    public async Task<IActionResult> Paquetes()
    {
        var pagina = await Pagina<AdminPaqueteViewModel>("paquetes");
        pagina.Servicios = await Lista<AdminServicioViewModel>("servicios");
        return View(pagina);
    }

    public async Task<IActionResult> Horarios()
    {
        var pagina = await Pagina<AdminHorarioViewModel>("horarios");
        pagina.Medicos = await Lista<AdminMedicoViewModel>("medicos");
        pagina.Clinicas = await Lista<AdminClinicaViewModel>("clinicas");
        return View(pagina);
    }

    #endregion

    #region Guardar (crear / editar)

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> GuardarEspecialidad(AdminEspecialidadViewModel m) =>
        Guardar("especialidades", m.EspecialidadId, new { m.Nombre, m.Descripcion });

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> GuardarMedico(AdminMedicoViewModel m) =>
        Guardar("medicos", m.MedicoId, new { m.EspecialidadId, m.Nombre, m.Apellidos, m.CodigoProfesional, m.CorreoContacto, m.Biografia });

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> GuardarClinica(AdminClinicaViewModel m)
    {
        if (!string.IsNullOrWhiteSpace(m.Provincia) && !AdminClinicaViewModel.Provincias.Contains(m.Provincia))
            ModelState.AddModelError(nameof(m.Provincia), "Seleccione una provincia válida.");
        return Guardar("clinicas", m.ClinicaId, new { m.Nombre, m.Provincia, m.Canton, m.DireccionExacta, m.Telefono, m.UrlMapa });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> GuardarServicio(AdminServicioViewModel m)
    {
        // Duración en múltiplos de 5 y precio con máximo 2 decimales
        if (m.DuracionMinutos % 5 != 0)
            ModelState.AddModelError(nameof(m.DuracionMinutos), "La duración debe ser múltiplo de 5 minutos.");
        if (m.PrecioReferencia.HasValue && decimal.Round(m.PrecioReferencia.Value, 2) != m.PrecioReferencia.Value)
            ModelState.AddModelError(nameof(m.PrecioReferencia), "Use como máximo dos decimales.");
        return Guardar("servicios", m.ServicioId, new { EspecialidadId = m.EspecialidadId is > 0 ? m.EspecialidadId : null, m.Nombre, m.Descripcion, m.DuracionMinutos, m.PrecioReferencia });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> GuardarPaquete(AdminPaqueteViewModel m) =>
        Guardar("paquetes", m.PaqueteId, new { m.Nombre, m.Descripcion, m.PrecioReferencia, ServiciosIds = m.ServiciosSeleccionados });

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> GuardarHorario(AdminHorarioViewModel m)
    {
        if (m.HoraFin <= m.HoraInicio)
            ModelState.AddModelError(nameof(m.HoraFin), "La hora de fin debe ser posterior a la de inicio.");
        return Guardar("horarios", m.HorarioId, new { m.MedicoId, m.ClinicaId, m.DiaSemana, m.HoraInicio, m.HoraFin });
    }

    #endregion

    #region Activar / desactivar

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(string catalogo, int id, bool activo)
    {
        if (!CatalogosPermitidos.Contains(catalogo) || id <= 0)
            return Json(new { ok = false, mensaje = "Seleccione un registro válido." });
        var r = await api.PutAsync<object, MensajeResponse>($"api/admin/{catalogo}/{id}/estado", new { Activo = activo });
        if (r.StatusCode == 401) Response.StatusCode = 401;
        return Json(new { ok = r.Success, mensaje = r.Message });
    }

    #endregion

    #region Cuenta del médico

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> VincularCuentaMedico(int id, string? correo, string? contrasena)
    {
        if (id <= 0 || string.IsNullOrWhiteSpace(correo) || !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(correo))
            return Json(new { ok = false, mensaje = "Escriba un correo válido, por ejemplo nombre@medifast.cr." });
        var r = await api.PutAsync<object, MensajeResponse>($"api/admin/medicos/{id}/cuenta",
            new { Correo = correo.Trim(), Contrasena = string.IsNullOrWhiteSpace(contrasena) ? null : contrasena });
        if (r.StatusCode == 401) Response.StatusCode = 401;
        return Json(new { ok = r.Success, mensaje = r.Message });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DesvincularCuentaMedico(int id)
    {
        var r = await api.PutAsync<object, MensajeResponse>($"api/admin/medicos/{id}/cuenta/quitar", new { });
        if (r.StatusCode == 401) Response.StatusCode = 401;
        return Json(new { ok = r.Success, mensaje = r.Message });
    }

    #endregion

    #region Utilidades

    private static readonly HashSet<string> CatalogosPermitidos = ["especialidades", "medicos", "clinicas", "servicios", "paquetes", "horarios"];

    private async Task<CatalogoAdminPagina<T>> Pagina<T>(string catalogo)
    {
        var r = await api.GetAsync<List<T>>($"api/admin/{catalogo}");
        ViewBag.Error = r.Success ? null : r.Message;
        return new CatalogoAdminPagina<T> { Registros = r.Data ?? [] };
    }

    private async Task<List<T>> Lista<T>(string catalogo) =>
        (await api.GetAsync<List<T>>($"api/admin/{catalogo}")).Data ?? [];

    // POST si es nuevo, PUT si se edita. Devuelve los errores por campo para el modal
    private async Task<IActionResult> Guardar(string catalogo, int id, object datos)
    {
        if (!ModelState.IsValid)
        {
            var errores = ModelState.Where(e => e.Value?.Errors.Count > 0)
                .ToDictionary(e => e.Key, e => e.Value!.Errors.First().ErrorMessage);
            return Json(new { ok = false, mensaje = "Revise los campos marcados.", errores });
        }

        var r = id > 0
            ? await api.PutAsync<object, MensajeResponse>($"api/admin/{catalogo}/{id}", datos)
            : await api.PostAsync<object, MensajeResponse>($"api/admin/{catalogo}", datos);
        if (r.StatusCode == 401) Response.StatusCode = 401;
        return Json(new { ok = r.Success, mensaje = r.Message });
    }

    #endregion
}
