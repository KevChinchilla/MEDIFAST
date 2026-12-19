using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediFast.API.Controllers;

[ApiController]
[Route("api/cuenta")]
[Authorize]
public class CuentaController(IUsuarioRepository usuarios, IAuthService auth) : ControllerBase
{
    [HttpGet("perfil")]
    public async Task<IActionResult> Perfil()
    {
        var perfil = await usuarios.ObtenerPerfilAsync(UsuarioId());
        return perfil is null ? NotFound() : Ok(perfil);
    }

    [HttpPut("perfil")]
    public async Task<IActionResult> ActualizarPerfil(ActualizarPerfilRequest request)
    {
        await usuarios.ActualizarPerfilAsync(UsuarioId(), request);
        return Ok(new { mensaje = "Sus datos se actualizaron." });
    }

    [HttpPut("contrasena")]
    public async Task<IActionResult> CambiarContrasena(CambiarContrasenaRequest request)
    {
        var correo = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        var resultado = await auth.CambiarContrasenaAsync(UsuarioId(), correo, request);
        return resultado.Exito ? Ok(new { mensaje = resultado.Mensaje }) : BadRequest(new { mensaje = resultado.Mensaje });
    }

    private int UsuarioId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
