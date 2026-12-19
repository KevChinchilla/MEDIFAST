using MediFast.Web.Filters;
using MediFast.Web.Models;
using MediFast.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MediFast.Web.Controllers;

[SessionAuthorize]
[SessionRole("Administrador")]
public class AdminController(IMediFastApiClient api) : Controller
{
    #region Panel

    public async Task<IActionResult> Index()
    {
        var r = await api.GetAsync<AdminDashboardViewModel>("api/admin/dashboard");
        ViewBag.Error = r.Success ? null : r.Message;
        return View(r.Data ?? new AdminDashboardViewModel());
    }

    #endregion

    #region Usuarios

    public async Task<IActionResult> Usuarios()
    {
        var r = await api.GetAsync<List<AdminUsuarioViewModel>>("api/admin/usuarios");
        ViewBag.Error = r.Success ? null : r.Message;
        ViewBag.UsuarioActualId = HttpContext.Session.GetString("UsuarioId");
        return View(r.Data ?? []);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstadoUsuario(int id, bool activo)
    {
        var r = await api.PutAsync<object, MensajeResponse>($"api/admin/usuarios/{id}/estado", new { Activo = activo });
        return Resultado(r);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarRol(int id, byte rolId, bool asignar)
    {
        var r = await api.PutAsync<object, MensajeResponse>($"api/admin/usuarios/{id}/roles", new { RolId = rolId, Asignar = asignar });
        return Resultado(r);
    }

    #endregion

    #region Citas

    public async Task<IActionResult> Citas(FiltroCitasAdminViewModel filtro)
    {
        // Sin filtros se muestran de hoy en adelante
        if (Request.Query.Count == 0) filtro.Desde = DateTime.Today;

        var query = new List<string>();
        if (filtro.Desde.HasValue) query.Add($"desde={filtro.Desde:yyyy-MM-dd}");
        if (filtro.Hasta.HasValue) query.Add($"hasta={filtro.Hasta:yyyy-MM-dd}");
        if (filtro.ClinicaId is > 0) query.Add($"clinicaId={filtro.ClinicaId}");
        if (filtro.MedicoId is > 0) query.Add($"medicoId={filtro.MedicoId}");
        if (filtro.EstadoCitaId is > 0) query.Add($"estadoCitaId={filtro.EstadoCitaId}");

        var citas = await api.GetAsync<List<AdminCitaViewModel>>("api/admin/citas" + (query.Count > 0 ? "?" + string.Join('&', query) : string.Empty));
        ViewBag.Error = citas.Success ? null : citas.Message;

        return View(new AdminCitasPagina
        {
            Filtro = filtro,
            Citas = citas.Data ?? [],
            Clinicas = (await api.GetAsync<List<ClinicaViewModel>>("api/clinicas")).Data ?? [],
            Medicos = (await api.GetAsync<List<MedicoViewModel>>("api/medicos")).Data ?? [],
            Estados = (await api.GetAsync<List<EstadoCitaViewModel>>("api/admin/estados-cita")).Data ?? []
        });
    }

    public async Task<IActionResult> DetalleCita(int id)
    {
        var r = await api.GetAsync<CitaDetalleViewModel>($"api/citas/{id}");
        if (!r.Success || r.Data is null)
        {
            TempData["Error"] = r.Message;
            return RedirectToAction(nameof(Citas));
        }
        return View(r.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarAsistencia(int id, byte estadoCitaId, string? observacion)
    {
        var r = await api.PutAsync<object, MensajeResponse>($"api/admin/citas/{id}/estado", new { EstadoCitaId = estadoCitaId, Observacion = observacion });
        return Resultado(r);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelarCita(int id, string? observacion)
    {
        if (observacion?.Length > 250) return Json(new { ok = false, mensaje = "La observación no puede superar 250 caracteres." });
        var r = await api.PutAsync<object, MensajeResponse>($"api/citas/{id}/cancelacion", new { Observacion = observacion });
        return Resultado(r);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReprogramarCita(int id, DateTime? nuevaFechaHoraInicio)
    {
        if (nuevaFechaHoraInicio is null) return Json(new { ok = false, mensaje = "Elija un horario disponible del calendario." });
        var r = await api.PutAsync<object, MensajeResponse>($"api/citas/{id}/reprogramacion", new { NuevaFechaHoraInicio = nuevaFechaHoraInicio });
        return Resultado(r);
    }

    [HttpGet]
    public async Task<IActionResult> DisponibilidadCita(int medicoId, int clinicaId, int servicioId, DateTime? desde)
    {
        var resultado = await DisponibilidadService.ConsultarAsync(api, medicoId, clinicaId, servicioId, desde, 7);
        return StatusCode(resultado.Codigo, resultado.Cuerpo);
    }

    #endregion

    #region Auditoría

    public async Task<IActionResult> Auditoria()
    {
        var notificaciones = await api.GetAsync<List<NotificacionViewModel>>("api/admin/notificaciones?top=100");
        var errores = await api.GetAsync<List<RegistroErrorViewModel>>("api/admin/errores?top=100");
        ViewBag.Error = notificaciones.Success && errores.Success ? null : (notificaciones.Success ? errores.Message : notificaciones.Message);
        return View(new AuditoriaViewModel { Notificaciones = notificaciones.Data ?? [], Errores = errores.Data ?? [] });
    }

    #endregion

    private JsonResult Resultado(ApiResponse<MensajeResponse> r)
    {
        if (r.StatusCode == 401) Response.StatusCode = 401;
        return Json(new { ok = r.Success, mensaje = r.Message, correoEnviado = r.Data?.CorreoEnviado ?? true });
    }
}
