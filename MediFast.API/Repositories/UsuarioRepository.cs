using Dapper;
using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using MediFast.API.Models;
using System.Data;

namespace MediFast.API.Repositories;

public class UsuarioRepository(ISqlConnectionFactory factory) : IUsuarioRepository
{
    public async Task<int> RegistrarAsync(RegistroUsuarioRequest request, string hash)
    {
        await using var cn = factory.CreateConnection();
        return await cn.ExecuteScalarAsync<int>("sp_Usuario_Registrar", new
        {
            request.Nombre,
            request.Apellidos,
            request.Correo,
            request.Telefono,
            ContrasenaHash = hash,
            request.TipoIdentificacion,
            request.Identificacion,
            request.FechaNacimiento
        }, commandType: CommandType.StoredProcedure);
    }

    public async Task<UsuarioAuthRecord?> ObtenerPorCorreoAsync(string correo)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryFirstOrDefaultAsync<UsuarioAuthRecord>("sp_Usuario_ObtenerPorCorreo", new { Correo = correo }, commandType: CommandType.StoredProcedure);
    }

    public async Task RegistrarIntentoAsync(int usuarioId, bool exito)
    {
        await using var cn = factory.CreateConnection();
        await cn.ExecuteAsync("sp_Usuario_RegistrarIntento", new { UsuarioId = usuarioId, Exito = exito }, commandType: CommandType.StoredProcedure);
    }

    public async Task<string?> ObtenerHashAsync(int usuarioId)
    {
        await using var cn = factory.CreateConnection();
        return await cn.ExecuteScalarAsync<string?>("sp_Usuario_ObtenerHash", new { UsuarioId = usuarioId }, commandType: CommandType.StoredProcedure);
    }

    public async Task CambiarContrasenaAsync(int usuarioId, string hash)
    {
        await using var cn = factory.CreateConnection();
        await cn.ExecuteAsync("sp_Usuario_CambiarContrasena", new { UsuarioId = usuarioId, ContrasenaHash = hash }, commandType: CommandType.StoredProcedure);
    }

    public async Task<PerfilUsuarioDto?> ObtenerPerfilAsync(int usuarioId)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryFirstOrDefaultAsync<PerfilUsuarioDto>("sp_Usuario_ObtenerPerfil", new { UsuarioId = usuarioId }, commandType: CommandType.StoredProcedure);
    }

    public async Task ActualizarPerfilAsync(int usuarioId, ActualizarPerfilRequest request)
    {
        await using var cn = factory.CreateConnection();
        await cn.ExecuteAsync("sp_Usuario_ActualizarPerfil", new
        {
            UsuarioId = usuarioId,
            request.Nombre,
            request.Apellidos,
            request.Telefono,
            request.ContactoEmergenciaNombre,
            request.ContactoEmergenciaTelefono,
            request.PreferenciaTextoAmpliado
        }, commandType: CommandType.StoredProcedure);
    }

    public async Task CrearRecuperacionAsync(int usuarioId, byte[] tokenHash, DateTime expiracion, string? ip)
    {
        await using var cn = factory.CreateConnection();
        await cn.ExecuteAsync("sp_Recuperacion_Crear", new
        {
            UsuarioId = usuarioId,
            TokenHash = tokenHash,
            FechaExpiracion = expiracion,
            DireccionIp = ip
        }, commandType: CommandType.StoredProcedure);
    }

    public async Task<RecuperacionRecord?> ObtenerRecuperacionAsync(byte[] tokenHash)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryFirstOrDefaultAsync<RecuperacionRecord>("sp_Recuperacion_Obtener", new { TokenHash = tokenHash }, commandType: CommandType.StoredProcedure);
    }

    public async Task ConsumirRecuperacionAsync(byte[] tokenHash, string nuevoHash)
    {
        await using var cn = factory.CreateConnection();
        await cn.ExecuteAsync("sp_Recuperacion_Consumir", new { TokenHash = tokenHash, ContrasenaHash = nuevoHash }, commandType: CommandType.StoredProcedure);
    }
}
