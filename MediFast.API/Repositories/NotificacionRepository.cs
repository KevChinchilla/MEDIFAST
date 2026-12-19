using Dapper;
using MediFast.API.Interfaces;
using System.Data;

namespace MediFast.API.Repositories;

public class NotificacionRepository(ISqlConnectionFactory factory) : INotificacionRepository
{
    public async Task<long> RegistrarAsync(int usuarioId, int? citaId, string tipo, string correo, string asunto)
    {
        await using var cn = factory.CreateConnection();
        return await cn.ExecuteScalarAsync<long>("sp_Notificacion_Registrar", new { UsuarioId = usuarioId, CitaId = citaId, Tipo = tipo, CorreoDestino = correo, Asunto = asunto }, commandType: CommandType.StoredProcedure);
    }

    public async Task ActualizarEstadoAsync(long notificacionId, string estado, string? detalleError)
    {
        await using var cn = factory.CreateConnection();
        await cn.ExecuteAsync("sp_Notificacion_ActualizarEstado", new { NotificacionId = notificacionId, Estado = estado, DetalleError = detalleError }, commandType: CommandType.StoredProcedure);
    }
}
