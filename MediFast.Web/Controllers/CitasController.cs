using MediFast.Web.Filters;
using MediFast.Web.Helpers;
using MediFast.Web.Models;
using MediFast.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MediFast.Web.Controllers;

[SessionAuthorize]
[SessionRole("Paciente")]
public class CitasController(IMediFastApiClient api) : Controller
{
    private const int DiasPorPagina = 7;

    #region Consulta

    public async Task<IActionResult> Index()
    {
        var r = await api.GetAsync<List<CitaViewModel>>("api/citas");
        if (r.StatusCode == 401) return RedirectToAction("Login", "Cuenta");
        ViewBag.Error = r.Success ? null : r.Message;
        return View(r.Data ?? []);
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        if (id <= 0) return RedirectToAction(nameof(Index));
        var r = await api.GetAsync<CitaDetalleViewModel>($"api/citas/{id}");
        if (r.StatusCode == 401) return RedirectToAction("Login", "Cuenta");
        if (!r.Success || r.Data is null)
        {
            TempData["Error"] = r.Message;
            return RedirectToAction(nameof(Index));
        }
        return View(r.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Calendario(int? anio, int? mes, string? vista, DateTime? semana)
    {
        var hoy = DateTime.Today;
        var anioSeleccionado = anio is >= 2000 and <= 2100 ? anio.Value : hoy.Year;
        var mesSeleccionado = mes is >= 1 and <= 12 ? mes.Value : hoy.Month;
        var referenciaSemana = (semana ?? hoy).Date;
        var inicioSemana = referenciaSemana.AddDays(-(((int)referenciaSemana.DayOfWeek + 6) % 7));

        var respuesta = await api.GetAsync<List<CitaViewModel>>("api/citas");
        if (!respuesta.Success && respuesta.StatusCode == 401)
            return RedirectToAction("Login", "Cuenta");

        ViewBag.Error = respuesta.Success ? null : respuesta.Message;
        return View(new CalendarioCitasViewModel
        {
            Mes = new DateTime(anioSeleccionado, mesSeleccionado, 1),
            Vista = vista == "semana" ? "semana" : "mes",
            InicioSemana = inicioSemana,
            Citas = respuesta.Data ?? []
        });
    }

    // Descarga la cita en formato .ics para agregarla al calendario
    [HttpGet]
    public async Task<IActionResult> DescargarCalendario(int id)
    {
        var r = await api.GetAsync<CitaDetalleViewModel>($"api/citas/{id}");
        if (!r.Success || r.Data is null)
        {
            TempData["Error"] = r.Message;
            return RedirectToAction(nameof(Index));
        }
        var contenido = CalendarioIcs.Generar(r.Data, $"{Request.Scheme}://{Request.Host}");
        return File(System.Text.Encoding.UTF8.GetBytes(contenido), "text/calendar; charset=utf-8", $"cita-medifast-{id}.ics");
    }

    #endregion

    #region Agendar

    [HttpGet]
    public async Task<IActionResult> Agendar(int? servicioId)
    {
        var model = await CargarCatalogos(new AgendarCitaViewModel());
        if (servicioId is > 0 && model.Servicios.Any(s => s.ServicioId == servicioId)) model.ServicioId = servicioId.Value;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Agendar(AgendarCitaViewModel model)
    {
        ValidarFecha(model.FechaHoraInicio, nameof(model.FechaHoraInicio));
        if (!ModelState.IsValid) return View(await CargarCatalogos(model));

        var request = new { model.ServicioId, model.ClinicaId, model.MedicoId, model.FechaHoraInicio, model.MotivoConsulta };
        var r = await api.PostAsync<object, MensajeResponse>("api/citas", request);
        if (!r.Success)
        {
            ModelState.AddModelError(string.Empty, r.Message);
            return View(await CargarCatalogos(model));
        }
        TempData[r.Data?.CorreoEnviado == false ? "Advertencia" : "Mensaje"] = r.Message;
        return r.Data?.CitaId > 0
            ? RedirectToAction(nameof(Detalle), new { id = r.Data.CitaId })
            : RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> MedicosDisponibles(int clinicaId, short? especialidadId)
    {
        if (clinicaId <= 0) return BadRequest(new { mensaje = "Seleccione una clínica." });
        var url = $"api/medicos?clinicaId={clinicaId}" + (especialidadId is > 0 ? $"&especialidadId={especialidadId}" : string.Empty);
        var r = await api.GetAsync<List<MedicoViewModel>>(url);
        if (!r.Success) return StatusCode(r.StatusCode == 401 ? 401 : 502, new { mensaje = r.Message });
        return Json((r.Data ?? []).Select(m => new { m.MedicoId, m.NombreCompleto, m.Especialidad, m.Biografia }));
    }

    // Horarios libres agrupados por día (el navegador llama aquí y esto llama al API)
    [HttpGet]
    public async Task<IActionResult> Disponibilidad(int medicoId, int clinicaId, int servicioId, DateTime? desde)
    {
        var resultado = await DisponibilidadService.ConsultarAsync(api, medicoId, clinicaId, servicioId, desde, DiasPorPagina);
        return StatusCode(resultado.Codigo, resultado.Cuerpo);
    }

    #endregion

    #region Reprogramar y cancelar

    [HttpGet]
    public async Task<IActionResult> Reprogramar(int id)
    {
        if (id <= 0) return RedirectToAction(nameof(Index));
        var r = await api.GetAsync<CitaDetalleViewModel>($"api/citas/{id}");
        if (!r.Success || r.Data is null)
        {
            TempData["Error"] = r.Message;
            return RedirectToAction(nameof(Index));
        }
        if (!r.Data.PacientePuedeModificar)
        {
            TempData["Error"] = r.Data.EsActiva
                ? "Las citas solo pueden cambiarse o cancelarse hasta 2 horas antes. Si necesita ayuda, comuníquese con la clínica."
                : "Esta cita ya no puede modificarse porque fue cancelada o atendida.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        return View(new ReprogramarCitaViewModel { CitaId = id, Cita = r.Data });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reprogramar(ReprogramarCitaViewModel model)
    {
        if (model.CitaId <= 0)
            ModelState.AddModelError(string.Empty, "Seleccione una cita válida.");
        ValidarFecha(model.NuevaFechaHoraInicio, nameof(model.NuevaFechaHoraInicio));
        if (ModelState.IsValid)
        {
            var r = await api.PutAsync<object, MensajeResponse>($"api/citas/{model.CitaId}/reprogramacion", new { model.NuevaFechaHoraInicio });
            if (r.Success)
            {
                TempData[r.Data?.CorreoEnviado == false ? "Advertencia" : "Mensaje"] = r.Message;
                return RedirectToAction(nameof(Detalle), new { id = model.CitaId });
            }
            ModelState.AddModelError(string.Empty, r.Message);
        }
        model.Cita = (await api.GetAsync<CitaDetalleViewModel>($"api/citas/{model.CitaId}")).Data;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(int id, string? observacion)
    {
        if (id <= 0)
        {
            TempData["Error"] = "Seleccione una cita válida para cancelar.";
            return RedirectToAction(nameof(Index));
        }
        if (observacion?.Length > 250)
        {
            TempData["Error"] = "La observación no puede superar 250 caracteres.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        var r = await api.PutAsync<object, MensajeResponse>($"api/citas/{id}/cancelacion", new { Observacion = observacion });
        TempData[!r.Success ? "Error" : r.Data?.CorreoEnviado == false ? "Advertencia" : "Mensaje"] = r.Message;
        return RedirectToAction(nameof(Detalle), new { id });
    }

    #endregion

    #region Utilidades

    private void ValidarFecha(DateTime? fecha, string campo)
    {
        if (fecha is null) return; // [Required] ya informa el campo vacío.
        var ahora = DateTime.Now;
        if (fecha < ahora.AddHours(2))
            ModelState.AddModelError(campo, "Seleccione una fecha con al menos 2 horas de anticipación.");
        else if (fecha > ahora.AddDays(90))
            ModelState.AddModelError(campo, "La fecha no puede superar 90 días de anticipación.");
    }

    private async Task<AgendarCitaViewModel> CargarCatalogos(AgendarCitaViewModel model)
    {
        model.Servicios = (await api.GetAsync<List<ServicioViewModel>>("api/servicios")).Data ?? [];
        model.Clinicas = (await api.GetAsync<List<ClinicaViewModel>>("api/clinicas")).Data ?? [];
        model.Medicos = (await api.GetAsync<List<MedicoViewModel>>("api/medicos")).Data ?? [];
        return model;
    }

    #endregion
}
