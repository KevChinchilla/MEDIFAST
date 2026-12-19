using MediFast.API.DTOs;
using MediFast.API.Models;

namespace MediFast.API.Interfaces;

public interface IUsuarioRepository
{
    Task<int> RegistrarAsync(RegistroUsuarioRequest request, string hash);
    Task<UsuarioAuthRecord?> ObtenerPorCorreoAsync(string correo);
    Task RegistrarIntentoAsync(int usuarioId, bool exito);
    Task<string?> ObtenerHashAsync(int usuarioId);
    Task CambiarContrasenaAsync(int usuarioId, string hash);
    Task<PerfilUsuarioDto?> ObtenerPerfilAsync(int usuarioId);
    Task ActualizarPerfilAsync(int usuarioId, ActualizarPerfilRequest request);
    Task CrearRecuperacionAsync(int usuarioId, byte[] tokenHash, DateTime expiracion, string? ip);
    Task<RecuperacionRecord?> ObtenerRecuperacionAsync(byte[] tokenHash);
    Task ConsumirRecuperacionAsync(byte[] tokenHash, string nuevoHash);
}
