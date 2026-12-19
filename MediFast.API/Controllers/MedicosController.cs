using MediFast.API.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace MediFast.API.Controllers;
[ApiController, Route("api/medicos")]
public class MedicosController(ICatalogoRepository repo) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Get([FromQuery] short? especialidadId, [FromQuery] int? clinicaId) => Ok(await repo.ListarMedicosAsync(especialidadId, clinicaId));
}
