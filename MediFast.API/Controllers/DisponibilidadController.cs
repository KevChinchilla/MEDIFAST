using MediFast.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace MediFast.API.Controllers;
[ApiController, Route("api/disponibilidad"), Authorize]
public class DisponibilidadController(ICatalogoRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(int medicoId, int clinicaId, int servicioId, DateTime desde, DateTime hasta)
    {
        if ((hasta.Date - desde.Date).TotalDays > 31) return BadRequest(new { mensaje = "Seleccione un rango de fechas de hasta 31 días." });
        return Ok(await repo.ConsultarDisponibilidadAsync(medicoId, clinicaId, servicioId, desde, hasta));
    }
}
