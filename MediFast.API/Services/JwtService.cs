using MediFast.API.Interfaces;
using MediFast.API.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MediFast.API.Services;

public class JwtService(IConfiguration configuration) : IJwtService
{
    public (string Token, DateTime ExpiraUtc) CrearToken(UsuarioAuthRecord usuario)
    {
        var key = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Falta Jwt:Key.");
        var issuer = configuration["Jwt:Issuer"];
        var audience = configuration["Jwt:Audience"];
        var minutos = int.TryParse(configuration["Jwt:ExpiresMinutes"], out var m) ? m : 60;
        var expira = DateTime.UtcNow.AddMinutes(minutos);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.UsuarioId.ToString()),
            new(ClaimTypes.Email, usuario.Correo),
            new(ClaimTypes.Name, $"{usuario.Nombre} {usuario.Apellidos}".Trim())
        };

        if (usuario.PacienteId.HasValue)
            claims.Add(new Claim("PacienteId", usuario.PacienteId.Value.ToString()));

        foreach (var rol in usuario.Roles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            claims.Add(new Claim(ClaimTypes.Role, rol));

        var credenciales = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expira,
            signingCredentials: credenciales);

        return (new JwtSecurityTokenHandler().WriteToken(jwt), expira);
    }
}
