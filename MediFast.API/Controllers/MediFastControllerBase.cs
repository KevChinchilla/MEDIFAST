using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediFast.API.Controllers;

// Datos del usuario logueado, siempre tomados del token
public abstract class MediFastControllerBase : ControllerBase
{
    protected int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    protected int? PacienteId => int.TryParse(User.FindFirstValue("PacienteId"), out var id) ? id : null;
    protected bool EsAdministrador => User.IsInRole("Administrador");
    protected string CorreoUsuario => User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
}
