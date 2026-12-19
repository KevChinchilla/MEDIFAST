using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace MediFast.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("registro")]
    [AllowAnonymous]
    public async Task<IActionResult> Registro(RegistroUsuarioRequest request)
    {
        try
        {
            await auth.RegistrarAsync(request);
            return Ok(new { mensaje = "Su cuenta se creó correctamente. Ya puede iniciar sesión." });
        }
        catch (SqlException ex) when (ex.Number is 50101 or 50102)
        {
            return Conflict(new { mensaje = ex.Number == 50101 ? "Ya existe una cuenta con ese correo." : "Ya existe un paciente registrado con esa identificación." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        try
        {
            var resultado = await auth.LoginAsync(request);
            return resultado is null
                ? Unauthorized(new { mensaje = "El correo o la contraseña no son correctos." })
                : Ok(resultado);
        }
        catch (InvalidOperationException ex) when (ex.Message == "CUENTA_BLOQUEADA")
        {
            return StatusCode(423, new { mensaje = "Por seguridad, su cuenta está bloqueada temporalmente. Intente de nuevo en 15 minutos o recupere su contraseña." });
        }
    }

    [HttpPost("recuperacion")]
    [AllowAnonymous]
    public async Task<IActionResult> Recuperacion(RecuperacionRequest request)
    {
        await auth.SolicitarRecuperacionAsync(request, HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(new { mensaje = "Si el correo está registrado, recibirá un enlace para restablecer su contraseña en los próximos minutos." });
    }

    [HttpPost("restablecimiento")]
    [AllowAnonymous]
    public async Task<IActionResult> Restablecimiento(RestablecimientoRequest request)
    {
        var ok = await auth.RestablecerAsync(request);
        return ok
            ? Ok(new { mensaje = "Su contraseña se restableció. Ya puede iniciar sesión." })
            : BadRequest(new { mensaje = "El enlace no es válido o ya expiró. Solicite uno nuevo." });
    }
}
