using MediFast.API.DTOs;

namespace MediFast.API.Interfaces;

public interface IAuthService
{
    Task RegistrarAsync(RegistroUsuarioRequest request);
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task SolicitarRecuperacionAsync(RecuperacionRequest request, string? ip);
    Task<bool> RestablecerAsync(RestablecimientoRequest request);
    Task<(bool Exito, string Mensaje)> CambiarContrasenaAsync(int usuarioId, string correo, CambiarContrasenaRequest request);
}
