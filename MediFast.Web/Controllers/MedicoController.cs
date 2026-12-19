using MediFast.Web.Filters;
using MediFast.Web.Models;
using MediFast.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MediFast.Web.Controllers;

[SessionAuthorize]
[SessionRole("Medico")]
public class MedicoController(IMediFastApiClient api) : Controller
{
    #region Panel y agenda

    public async Task<IActionResult> Index()
    {
        var perfil = await api.GetAsync<MedicoPerfilViewModel>("api/medico/perfil");
        var resumen = await api.GetAsync<MedicoResumenViewModel>("api/medico/resumen");
        var hoy = DateTime.Today;
        var agenda = await api.GetAsync<List<AgendaCitaViewModel>>($"api/medico/agenda?desde={hoy.AddDays(-7):yyyy-MM-dd}&hasta={hoy.AddDays(7):yyyy-MM-dd}");
        ViewBag.Error = perfil.Success && resumen.Success && agenda.Success ? null : (!perfil.Success ? perfil.Message : !resumen.Success ? resumen.Message : agenda.Message);

        var citas = agenda.Data ?? [];
        return View(new MedicoPanelViewModel
        {
            Perfil = perfil.Data ?? new(),
            Resumen = resumen.Data ?? new(),
            CitasHoy = citas.Where(c => c.FechaHoraInicio.Date == hoy && c.EstadoCitaId != 3).ToList(),
            Proximas = citas.Where(c => c.FechaHoraInicio.Date > hoy && c.Activa).Take(6).ToList(),
            Pendientes = citas.Where(c => c.PuedeRegistrarAsistencia && c.FechaHoraInicio.Date < hoy).ToList()
        });
    }

    public async Task<IActionResult> Agenda(MedicoAgendaViewModel filtro)
    {
        filtro.Desde ??= DateTime.Today;
        filtro.Hasta ??= filtro.Desde.Value.AddDays(30);
        var url = $"api/medico/agenda?desde={filtro.Desde:yyyy-MM-dd}&hasta={filtro.Hasta:yyyy-MM-dd}" + (filtro.Estado is > 0 ? $"&estado={filtro.Estado}" : "");
        var r = await api.GetAsync<List<AgendaCitaViewModel>>(url);
        ViewBag.Error = r.Success ? null : r.Message;
        filtro.Citas = r.Data ?? [];
        return View(filtro);
    }

    public async Task<IActionResult> Semana(DateTime? desde)
    {
        var r = await api.GetAsync<SemanaAgendaViewModel>($"api/medico/semana?desde={(desde ?? DateTime.Today):yyyy-MM-dd}");
        ViewBag.Error = r.Success ? null : r.Message;
        return View(r.Data ?? new SemanaAgendaViewModel { Desde = DateTime.Today, Hasta = DateTime.Today.AddDays(6) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarAsistencia(int id, byte estadoCitaId, string? observacion)
    {
        if (estadoCitaId is not (4 or 5)) return Json(new { ok = false, mensaje = "Seleccione Atendida o No asistió." });
        if (observacion?.Length > 250) return Json(new { ok = false, mensaje = "La observación no puede superar 250 caracteres." });
        var r = await api.PutAsync<object, MensajeResponse>($"api/medico/citas/{id}/asistencia", new { EstadoCitaId = estadoCitaId, Observacion = observacion });
        return Resultado(r);
    }

    #endregion

    #region Bloqueos

    public async Task<IActionResult> Bloqueos()
    {
        var r = await api.GetAsync<List<BloqueoViewModel>>("api/medico/bloqueos");
        ViewBag.Error = r.Success ? null : r.Message;
        return View(new MedicoBloqueosViewModel { Bloqueos = r.Data ?? [] });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearBloqueo(CrearBloqueoViewModel m)
    {
        if (m.FechaHoraInicio.HasValue && m.FechaHoraFin.HasValue && m.FechaHoraFin <= m.FechaHoraInicio)
            ModelState.AddModelError(nameof(m.FechaHoraFin), "La hora final debe ser posterior a la hora inicial.");
        if (!ModelState.IsValid)
        {
            var errores = ModelState.Where(e => e.Value?.Errors.Count > 0)
                .ToDictionary(e => e.Key, e => e.Value!.Errors.First().ErrorMessage);
            return Json(new { ok = false, mensaje = "Revise los datos del bloqueo.", errores });
        }
        var r = await api.PostAsync<object, MensajeResponse>("api/medico/bloqueos", new { m.FechaHoraInicio, m.FechaHoraFin, m.Motivo });
        return Resultado(r);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> QuitarBloqueo(int id)
    {
        var r = await api.PutAsync<object, MensajeResponse>($"api/medico/bloqueos/{id}/anulacion", new { });
        return Resultado(r);
    }

    #endregion

    private JsonResult Resultado(ApiResponse<MensajeResponse> r)
    {
        if (r.StatusCode == 401) Response.StatusCode = 401;
        return Json(new { ok = r.Success, mensaje = r.Message });
    }
}
