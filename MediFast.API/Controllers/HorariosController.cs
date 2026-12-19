using MediFast.API.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace MediFast.API.Controllers;
[ApiController, Route("api/horarios")]
public class HorariosController(ICatalogoRepository repo) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Get([FromQuery] int? medicoId, [FromQuery] int? clinicaId) => Ok(await repo.ListarHorariosAsync(medicoId, clinicaId));
}
