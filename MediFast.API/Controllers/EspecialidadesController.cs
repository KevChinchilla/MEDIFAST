using MediFast.API.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace MediFast.API.Controllers;
[ApiController, Route("api/especialidades")]
public class EspecialidadesController(ICatalogoRepository repo) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Get() => Ok(await repo.ListarEspecialidadesAsync());
}
