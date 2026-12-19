using MediFast.Web.Models;
using MediFast.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MediFast.Web.Controllers;

public class HomeController(IMediFastApiClient api) : Controller
{
    public async Task<IActionResult> Index()
    {
        var modelo = new InicioViewModel();
        var roles = HttpContext.Session.GetString("Roles") ?? string.Empty;
        if (roles.Contains("Paciente") && !string.IsNullOrWhiteSpace(Request.Cookies["MediFastToken"]))
        {
            var r = await api.GetAsync<List<CitaViewModel>>("api/citas");
            modelo.ProximasCitas = (r.Data ?? [])
                .Where(c => c.Estado is "Agendada" or "Reprogramada" && c.FechaHoraFin >= DateTime.Now)
                .OrderBy(c => c.FechaHoraInicio).Take(3).ToList();
        }
        return View(modelo);
    }

    public IActionResult Acerca() => View();
    public IActionResult Ayuda() => View();

    [Route("Home/Error")]
    public IActionResult Error()
    {
        ViewBag.CorrelacionId = HttpContext.Session.GetString("ErrorCorrelacionId");
        return View();
    }
}
