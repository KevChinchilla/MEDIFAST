using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using System.Security.Cryptography;

namespace MediFast.API.Services;

public class AuthService(
    IUsuarioRepository usuarios,
    IJwtService jwt,
    INotificacionService notificaciones,
    IConfiguration configuration) : IAuthService
{
    private const int MinutosVigenciaRecuperacion = 30;

    public async Task RegistrarAsync(RegistroUsuarioRequest request)
    {
        request.Nombre = request.Nombre.Trim();
        request.Apellidos = request.Apellidos.Trim();
        request.Correo = request.Correo.Trim().ToLowerInvariant();
        request.Telefono = string.IsNullOrWhiteSpace(request.Telefono) ? null : request.Telefono.Trim();
        request.TipoIdentificacion = request.TipoIdentificacion.Trim();
        request.Identificacion = request.Identificacion.Trim();

        ValidarIdentificacion(request.TipoIdentificacion, request.Identificacion);
        ValidarFechaNacimiento(request.FechaNacimiento);
        var hash = BCrypt.Net.BCrypt.HashPassword(request.Contrasena, 12);
        await usuarios.RegistrarAsync(request, hash);
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var usuario = await usuarios.ObtenerPorCorreoAsync(request.Correo.Trim());
        if (usuario is null || !usuario.Activo)
            return null;

        if (usuario.BloqueadoHasta.HasValue && usuario.BloqueadoHasta.Value > DateTime.Now)
            throw new InvalidOperationException("CUENTA_BLOQUEADA");

        var correcto = BCrypt.Net.BCrypt.Verify(request.Contrasena, usuario.ContrasenaHash);
        await usuarios.RegistrarIntentoAsync(usuario.UsuarioId, correcto);

        if (!correcto)
            return null;

        var token = jwt.CrearToken(usuario);
        return new LoginResponse
        {
            Token = token.Token,
            ExpiraUtc = token.ExpiraUtc,
            UsuarioId = usuario.UsuarioId,
            PacienteId = usuario.PacienteId,
            NombreCompleto = $"{usuario.Nombre} {usuario.Apellidos}".Trim(),
            Correo = usuario.Correo,
            Roles = usuario.Roles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
        };
    }

    public async Task SolicitarRecuperacionAsync(RecuperacionRequest request, string? ip)
    {
        // Siempre se responde lo mismo para no revelar si el correo existe
        var usuario = await usuarios.ObtenerPorCorreoAsync(request.Correo.Trim());
        if (usuario is null || !usuario.Activo)
            return;

        var tokenBytes = RandomNumberGenerator.GetBytes(32);
        var token = Convert.ToBase64String(tokenBytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
        var tokenHash = SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token));
        var expiracion = DateTime.Now.AddMinutes(MinutosVigenciaRecuperacion);
        await usuarios.CrearRecuperacionAsync(usuario.UsuarioId, tokenHash, expiracion, ip);

        var baseUrl = configuration["AppUrls:WebBaseUrl"]?.TrimEnd('/') ?? "https://localhost:7191";
        var enlace = $"{baseUrl}/Cuenta/Restablecer?token={Uri.EscapeDataString(token)}";

        await notificaciones.EnviarAsync(usuario.UsuarioId, null, TiposNotificacion.RecuperacionContrasena, usuario.Correo,
            new Dictionary<string, string?>
            {
                ["NOMBRE"] = usuario.Nombre,
                ["ENLACE"] = enlace,
                ["MINUTOS"] = MinutosVigenciaRecuperacion.ToString()
            });
    }

    public async Task<bool> RestablecerAsync(RestablecimientoRequest request)
    {
        var hashToken = SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(request.Token));
        var solicitud = await usuarios.ObtenerRecuperacionAsync(hashToken);
        if (solicitud is null)
            return false;

        var nuevoHash = BCrypt.Net.BCrypt.HashPassword(request.NuevaContrasena, 12);
        await usuarios.ConsumirRecuperacionAsync(hashToken, nuevoHash);
        return true;
    }

    public async Task<(bool Exito, string Mensaje)> CambiarContrasenaAsync(int usuarioId, string correo, CambiarContrasenaRequest request)
    {
        var actualHash = await usuarios.ObtenerHashAsync(usuarioId);
        if (actualHash is null || !BCrypt.Net.BCrypt.Verify(request.ContrasenaActual, actualHash))
            return (false, "La contraseña actual no es correcta.");

        if (BCrypt.Net.BCrypt.Verify(request.NuevaContrasena, actualHash))
            return (false, "La contraseña nueva debe ser distinta de la actual.");

        var nuevoHash = BCrypt.Net.BCrypt.HashPassword(request.NuevaContrasena, 12);
        await usuarios.CambiarContrasenaAsync(usuarioId, nuevoHash);

        var perfil = await usuarios.ObtenerPerfilAsync(usuarioId);
        var ahora = DateTime.Now;
        await notificaciones.EnviarAsync(usuarioId, null, TiposNotificacion.CambioContrasena, correo,
            new Dictionary<string, string?>
            {
                ["NOMBRE"] = perfil?.Nombre ?? "usuario",
                ["FECHA"] = ahora.ToString("dd/MM/yyyy"),
                ["HORA"] = ahora.ToString("HH:mm")
            });

        return (true, "Su contraseña se actualizó correctamente.");
    }

    private static void ValidarIdentificacion(string tipo, string identificacion)
    {
        var limpia = identificacion.Trim();
        var valida = tipo switch
        {
            "Nacional" => limpia.All(char.IsDigit) && limpia.Length == 9,
            "DIMEX" => limpia.All(char.IsDigit) && (limpia.Length == 11 || limpia.Length == 12),
            "Pasaporte" => limpia.All(char.IsLetterOrDigit) && limpia.Length is >= 6 and <= 20,
            _ => false
        };
        if (!valida) throw new ArgumentException("La identificación no tiene el formato correcto para el tipo seleccionado.");
    }

    private static void ValidarFechaNacimiento(DateTime? fecha)
    {
        if (!fecha.HasValue) return;
        var hoy = DateTime.Today;
        if (fecha.Value.Date > hoy || fecha.Value.Date < hoy.AddYears(-120))
            throw new ArgumentException("Revise la fecha de nacimiento.");
    }
}
