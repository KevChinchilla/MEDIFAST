using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediFast.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Administrador")]
public class AdminController(IAdminRepository admin) : MediFastControllerBase
{
    private const string MensajeUsuario = "Los cambios del usuario se guardaron.";

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard() => Ok(await admin.ObtenerDashboardAsync());

    #region Usuarios

    [HttpGet("usuarios")]
    public async Task<IActionResult> Usuarios() => Ok(await admin.ListarUsuariosAsync());

    [HttpPut("usuarios/{id:int}/estado")]
    public async Task<IActionResult> CambiarEstadoUsuario(int id, CambiarEstadoRequest request)
    {
        await admin.CambiarEstadoUsuarioAsync(id, request.Activo, UsuarioId);
        return Ok(new { mensaje = MensajeUsuario });
    }

    [HttpPut("usuarios/{id:int}/roles")]
    public async Task<IActionResult> AsignarRol(int id, AsignarRolRequest request)
    {
        await admin.AsignarRolAsync(id, request.RolId, request.Asignar, UsuarioId);
        return Ok(new { mensaje = MensajeUsuario });
    }

    #endregion

    #region Auditoría

    [HttpGet("notificaciones")]
    public async Task<IActionResult> Notificaciones([FromQuery] int top = 100) => Ok(await admin.ListarNotificacionesAsync(top));

    [HttpGet("errores")]
    public async Task<IActionResult> Errores([FromQuery] int top = 100) => Ok(await admin.ListarErroresAsync(top));

    #endregion
}
