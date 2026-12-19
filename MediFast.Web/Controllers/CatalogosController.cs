using MediFast.Web.Models;
using MediFast.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MediFast.Web.Controllers;

public class CatalogosController(IMediFastApiClient api) : Controller
{
    public async Task<IActionResult> Servicios()
    {
        var r = await api.GetAsync<List<ServicioViewModel>>("api/servicios");
        ViewBag.Error = r.Success ? null : r.Message;
        return View(r.Data ?? []);
    }

    public async Task<IActionResult> Paquetes()
    {
        var r = await api.GetAsync<List<PaqueteViewModel>>("api/paquetes");
        ViewBag.Error = r.Success ? null : r.Message;
        return View(r.Data ?? []);
    }

    public async Task<IActionResult> Clinicas()
    {
        var r = await api.GetAsync<List<ClinicaViewModel>>("api/clinicas");
        ViewBag.Error = r.Success ? null : r.Message;
        return View(r.Data ?? []);
    }

    public async Task<IActionResult> Medicos()
    {
        var medicos = await api.GetAsync<List<MedicoViewModel>>("api/medicos");
        var horarios = await api.GetAsync<List<HorarioViewModel>>("api/horarios");
        ViewBag.Error = medicos.Success ? null : medicos.Message;

        var porMedico = (horarios.Data ?? []).GroupBy(h => h.MedicoId).ToDictionary(g => g.Key, g => g.OrderBy(h => h.DiaSemana).ThenBy(h => h.HoraInicio).ToList());
        var modelo = (medicos.Data ?? []).Select(m => new MedicoPublicoViewModel
        {
            Medico = m,
            Horarios = porMedico.TryGetValue(m.MedicoId, out var lista) ? lista : []
        }).ToList();
        return View(modelo);
    }
}
