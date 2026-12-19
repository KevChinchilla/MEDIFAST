using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediFast.API.Controllers;

// Citas desde el panel de administración. Reprogramar y cancelar usan los endpoints de CitasController
[ApiController]
[Route("api/admin/citas")]
[Authorize(Roles = "Administrador")]
public class AdminCitasController(IAdminRepository admin) : MediFastControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] FiltroCitasAdmin filtro)
    {
        if (filtro.Desde.HasValue && filtro.Hasta.HasValue && filtro.Hasta < filtro.Desde)
            return BadRequest(new { mensaje = "La fecha final no puede ser anterior a la inicial." });
        return Ok(await admin.ListarCitasAsync(filtro));
    }

    [HttpPut("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, CambiarEstadoCitaRequest request)
    {
        await admin.CambiarEstadoCitaAsync(id, request.EstadoCitaId, UsuarioId, request.Observacion);
        return Ok(new { mensaje = request.EstadoCitaId == 4 ? "La cita quedó registrada como Atendida." : "La cita quedó registrada como No asistió." });
    }

    [HttpGet("/api/admin/estados-cita")]
    public async Task<IActionResult> Estados() => Ok(await admin.ListarEstadosCitaAsync());
}
