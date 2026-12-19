using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediFast.API.Controllers;

// CRUD de catálogos: GET lista, POST crea, PUT edita y PUT {id}/estado activa o desactiva
[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Administrador")]
public class AdminCatalogosController(IAdminRepository admin) : MediFastControllerBase
{
    private const string MensajeGuardado = "La información se guardó correctamente.";

    private static IActionResult Guardado(int id) => new OkObjectResult(new { id, mensaje = MensajeGuardado });
    private static IActionResult EstadoCambiado(bool activo) =>
        new OkObjectResult(new { mensaje = activo ? "El registro se activó correctamente." : "El registro se desactivó correctamente." });

    #region Especialidades

    [HttpGet("especialidades")]
    public async Task<IActionResult> Especialidades() => Ok(await admin.ListarEspecialidadesAsync());

    [HttpPost("especialidades")]
    public async Task<IActionResult> CrearEspecialidad(GuardarEspecialidadRequest r) { r.EspecialidadId = null; return Guardado(await admin.GuardarEspecialidadAsync(r)); }

    [HttpPut("especialidades/{id:int}")]
    public async Task<IActionResult> EditarEspecialidad(short id, GuardarEspecialidadRequest r) { r.EspecialidadId = id; return Guardado(await admin.GuardarEspecialidadAsync(r)); }

    [HttpPut("especialidades/{id:int}/estado")]
    public async Task<IActionResult> EstadoEspecialidad(short id, CambiarEstadoRequest r) { await admin.CambiarEstadoEspecialidadAsync(id, r.Activo); return EstadoCambiado(r.Activo); }

    #endregion

    #region Médicos

    [HttpGet("medicos")]
    public async Task<IActionResult> Medicos() => Ok(await admin.ListarMedicosAsync());

    [HttpPost("medicos")]
    public async Task<IActionResult> CrearMedico(GuardarMedicoRequest r) { r.MedicoId = null; return Guardado(await admin.GuardarMedicoAsync(r)); }

    [HttpPut("medicos/{id:int}")]
    public async Task<IActionResult> EditarMedico(int id, GuardarMedicoRequest r) { r.MedicoId = id; return Guardado(await admin.GuardarMedicoAsync(r)); }

    [HttpPut("medicos/{id:int}/estado")]
    public async Task<IActionResult> EstadoMedico(int id, CambiarEstadoRequest r) { await admin.CambiarEstadoMedicoAsync(id, r.Activo); return EstadoCambiado(r.Activo); }

    // La contraseña solo se usa si hay que crear la cuenta
    [HttpPut("medicos/{id:int}/cuenta")]
    public async Task<IActionResult> VincularCuentaMedico(int id, VincularCuentaMedicoRequest r)
    {
        var hash = string.IsNullOrWhiteSpace(r.Contrasena) ? null : BCrypt.Net.BCrypt.HashPassword(r.Contrasena, 12);
        await admin.VincularCuentaMedicoAsync(id, r.Correo, hash);
        return Ok(new { mensaje = $"La cuenta {r.Correo.Trim().ToLowerInvariant()} quedó vinculada al médico. Ya puede iniciar sesión con el rol Médico." });
    }

    [HttpPut("medicos/{id:int}/cuenta/quitar")]
    public async Task<IActionResult> DesvincularCuentaMedico(int id)
    {
        await admin.DesvincularCuentaMedicoAsync(id);
        return Ok(new { mensaje = "Se quitó la cuenta del médico." });
    }

    #endregion

    #region Clínicas

    [HttpGet("clinicas")]
    public async Task<IActionResult> Clinicas() => Ok(await admin.ListarClinicasAsync());

    [HttpPost("clinicas")]
    public async Task<IActionResult> CrearClinica(GuardarClinicaRequest r) { r.ClinicaId = null; return Guardado(await admin.GuardarClinicaAsync(r)); }

    [HttpPut("clinicas/{id:int}")]
    public async Task<IActionResult> EditarClinica(int id, GuardarClinicaRequest r) { r.ClinicaId = id; return Guardado(await admin.GuardarClinicaAsync(r)); }

    [HttpPut("clinicas/{id:int}/estado")]
    public async Task<IActionResult> EstadoClinica(int id, CambiarEstadoRequest r) { await admin.CambiarEstadoClinicaAsync(id, r.Activo); return EstadoCambiado(r.Activo); }

    #endregion

    #region Servicios

    [HttpGet("servicios")]
    public async Task<IActionResult> Servicios() => Ok(await admin.ListarServiciosAsync());

    [HttpPost("servicios")]
    public async Task<IActionResult> CrearServicio(GuardarServicioRequest r) { r.ServicioId = null; return Guardado(await admin.GuardarServicioAsync(r)); }

    [HttpPut("servicios/{id:int}")]
    public async Task<IActionResult> EditarServicio(int id, GuardarServicioRequest r) { r.ServicioId = id; return Guardado(await admin.GuardarServicioAsync(r)); }

    [HttpPut("servicios/{id:int}/estado")]
    public async Task<IActionResult> EstadoServicio(int id, CambiarEstadoRequest r) { await admin.CambiarEstadoServicioAsync(id, r.Activo); return EstadoCambiado(r.Activo); }

    #endregion

    #region Paquetes

    [HttpGet("paquetes")]
    public async Task<IActionResult> Paquetes() => Ok(await admin.ListarPaquetesAsync());

    [HttpPost("paquetes")]
    public async Task<IActionResult> CrearPaquete(GuardarPaqueteRequest r) { r.PaqueteId = null; return Guardado(await admin.GuardarPaqueteAsync(r)); }

    [HttpPut("paquetes/{id:int}")]
    public async Task<IActionResult> EditarPaquete(int id, GuardarPaqueteRequest r) { r.PaqueteId = id; return Guardado(await admin.GuardarPaqueteAsync(r)); }

    [HttpPut("paquetes/{id:int}/estado")]
    public async Task<IActionResult> EstadoPaquete(int id, CambiarEstadoRequest r) { await admin.CambiarEstadoPaqueteAsync(id, r.Activo); return EstadoCambiado(r.Activo); }

    #endregion

    #region Horarios

    [HttpGet("horarios")]
    public async Task<IActionResult> Horarios() => Ok(await admin.ListarHorariosAsync());

    [HttpPost("horarios")]
    public async Task<IActionResult> CrearHorario(GuardarHorarioRequest r) { r.HorarioId = null; return Guardado(await admin.GuardarHorarioAsync(r)); }

    [HttpPut("horarios/{id:int}")]
    public async Task<IActionResult> EditarHorario(int id, GuardarHorarioRequest r) { r.HorarioId = id; return Guardado(await admin.GuardarHorarioAsync(r)); }

    [HttpPut("horarios/{id:int}/estado")]
    public async Task<IActionResult> EstadoHorario(int id, CambiarEstadoRequest r) { await admin.CambiarEstadoHorarioAsync(id, r.Activo); return EstadoCambiado(r.Activo); }

    #endregion
}
