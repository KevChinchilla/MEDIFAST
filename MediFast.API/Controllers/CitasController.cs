using System.Globalization;
using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediFast.API.Controllers;

[ApiController]
[Route("api/citas")]
[Authorize]
public class CitasController(ICitaRepository citas, ICitaService servicio) : MediFastControllerBase
{
    private static readonly CultureInfo CulturaCr = new("es-CR");

    [HttpGet]
    [Authorize(Roles = "Paciente")]
    public async Task<IActionResult> Listar()
    {
        if (PacienteId is not int pacienteId) return Forbid();
        return Ok(await citas.ListarPorPacienteAsync(pacienteId));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detalle(int id)
    {
        var detalle = await citas.ObtenerDetalleAsync(id, PacienteId, EsAdministrador);
        return detalle is null ? NotFound(new { mensaje = "No encontramos esa cita en su cuenta." }) : Ok(detalle);
    }

    [HttpPost]
    [Authorize(Roles = "Paciente")]
    public async Task<IActionResult> Agendar(CrearCitaRequest request)
    {
        if (PacienteId is not int pacienteId) return Forbid();
        var resultado = await servicio.AgendarAsync(pacienteId, UsuarioId, request);
        var cuando = $"{resultado.FechaHoraInicio.ToString("dd/MM/yyyy", CulturaCr)} a las {resultado.FechaHoraInicio:HH:mm}";
        return Ok(new
        {
            resultado.CitaId,
            correoEnviado = resultado.CorreoEnviado,
            mensaje = resultado.CorreoEnviado
                ? $"Su cita quedó agendada para el {cuando}. Le enviamos un correo de confirmación."
                : $"Su cita quedó agendada para el {cuando}, pero no pudimos enviar el correo. Puede consultarla en «Mis citas»."
        });
    }

    [HttpPut("{id:int}/reprogramacion")]
    public async Task<IActionResult> Reprogramar(int id, ReprogramarCitaRequest request)
    {
        var resultado = await servicio.ReprogramarAsync(id, PacienteId, UsuarioId, request.NuevaFechaHoraInicio, EsAdministrador);
        var cuando = $"{resultado.FechaHoraInicio.ToString("dd/MM/yyyy", CulturaCr)} a las {resultado.FechaHoraInicio:HH:mm}";
        return Ok(new
        {
            correoEnviado = resultado.CorreoEnviado,
            mensaje = resultado.CorreoEnviado
                ? $"La cita se reprogramó para el {cuando}. Se envió un aviso por correo."
                : $"La cita se reprogramó para el {cuando}, pero no pudimos enviar el correo de aviso."
        });
    }

    [HttpPut("{id:int}/cancelacion")]
    public async Task<IActionResult> Cancelar(int id, CancelarCitaRequest request)
    {
        var resultado = await servicio.CancelarAsync(id, PacienteId, UsuarioId, request.Observacion, EsAdministrador);
        return Ok(new
        {
            correoEnviado = resultado.CorreoEnviado,
            mensaje = resultado.CorreoEnviado
                ? "La cita se canceló correctamente. Se envió un aviso por correo."
                : "La cita se canceló correctamente, pero no pudimos enviar el correo de aviso."
        });
    }
}
