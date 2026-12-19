using MediFast.API.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace MediFast.API.Controllers;
[ApiController, Route("api/clinicas")]
public class ClinicasController(ICatalogoRepository repo) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Get() => Ok(await repo.ListarClinicasAsync());
}
