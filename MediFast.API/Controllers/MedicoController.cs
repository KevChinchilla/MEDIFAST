using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediFast.API.Controllers;

// Todo lo del médico que inició sesión: el médico sale del token, nunca de la solicitud
[ApiController]
[Route("api/medico")]
[Authorize(Roles = "Medico")]
public class MedicoController(IMedicoRepository medicos, IMedicoAgendaService agenda) : MediFastControllerBase
{
    [HttpGet("perfil")]
    public async Task<IActionResult> Perfil()
    {
        var medico = await medicos.ObtenerPorUsuarioAsync(UsuarioId);
        return medico is null ? NotFound(new { mensaje = "Su cuenta no está vinculada a un médico." }) : Ok(medico);
    }

    [HttpGet("resumen")]
    public async Task<IActionResult> Resumen() => Ok(await medicos.ObtenerResumenAsync(UsuarioId));

    #region Agenda

    [HttpGet("agenda")]
    public async Task<IActionResult> Agenda(DateTime? desde, DateTime? hasta, byte? estado)
    {
        var inicio = (desde ?? DateTime.Today).Date;
        var fin = (hasta ?? inicio.AddDays(30)).Date;
        if (fin < inicio) return BadRequest(new { mensaje = "La fecha final no puede ser anterior a la inicial." });
        return Ok(await medicos.ListarAgendaAsync(UsuarioId, inicio, fin, estado));
    }

    [HttpGet("semana")]
    public async Task<IActionResult> Semana(DateTime? desde) => Ok(await agenda.ObtenerSemanaAsync(UsuarioId, desde));

    [HttpPut("citas/{id:int}/asistencia")]
    public async Task<IActionResult> Asistencia(int id, CambiarEstadoCitaRequest request)
    {
        await medicos.RegistrarAsistenciaAsync(UsuarioId, id, request.EstadoCitaId, request.Observacion);
        return Ok(new { mensaje = request.EstadoCitaId == 4 ? "La cita quedó registrada como Atendida." : "La cita quedó registrada como No asistió." });
    }

    #endregion

    #region Bloqueos

    [HttpGet("bloqueos")]
    public async Task<IActionResult> Bloqueos() => Ok(await medicos.ListarBloqueosAsync(UsuarioId, null, null));

    [HttpPost("bloqueos")]
    public async Task<IActionResult> CrearBloqueo(CrearBloqueoRequest request)
    {
        var id = await medicos.CrearBloqueoAsync(UsuarioId, request);
        return Ok(new { id, mensaje = $"El horario del {request.FechaHoraInicio:dd/MM/yyyy HH:mm} al {request.FechaHoraFin:dd/MM/yyyy HH:mm} quedó bloqueado." });
    }

    [HttpPut("bloqueos/{id:int}/anulacion")]
    public async Task<IActionResult> EliminarBloqueo(int id)
    {
        await medicos.EliminarBloqueoAsync(UsuarioId, id);
        return Ok(new { mensaje = "El bloqueo se quitó. Ese horario vuelve a estar disponible para los pacientes." });
    }

    #endregion
}
