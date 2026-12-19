using Dapper;
using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using System.Data;

namespace MediFast.API.Repositories;

public class MedicoRepository(ISqlConnectionFactory factory) : IMedicoRepository
{
    public async Task<MedicoCuentaDto?> ObtenerPorUsuarioAsync(int usuarioId)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryFirstOrDefaultAsync<MedicoCuentaDto>("sp_Medico_ObtenerPorUsuario", new { UsuarioId = usuarioId }, commandType: CommandType.StoredProcedure);
    }

    public async Task<MedicoResumenDto> ObtenerResumenAsync(int usuarioId)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryFirstOrDefaultAsync<MedicoResumenDto>("sp_Medico_Resumen", new { UsuarioId = usuarioId }, commandType: CommandType.StoredProcedure) ?? new MedicoResumenDto();
    }

    public async Task<IEnumerable<AgendaCitaDto>> ListarAgendaAsync(int usuarioId, DateTime desde, DateTime hasta, byte? estadoCitaId)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryAsync<AgendaCitaDto>("sp_Medico_Agenda",
            new { UsuarioId = usuarioId, Desde = desde.Date, Hasta = hasta.Date, EstadoCitaId = estadoCitaId }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<FranjaMedicoDto>> ListarHorarioAsync(int usuarioId)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryAsync<FranjaMedicoDto>("sp_Medico_Horario", new { UsuarioId = usuarioId }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<BloqueoDto>> ListarBloqueosAsync(int usuarioId, DateTime? desde, DateTime? hasta)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryAsync<BloqueoDto>("sp_Medico_Bloqueo_Listar",
            new { UsuarioId = usuarioId, Desde = desde?.Date, Hasta = hasta?.Date }, commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CrearBloqueoAsync(int usuarioId, CrearBloqueoRequest request)
    {
        await using var cn = factory.CreateConnection();
        return await cn.ExecuteScalarAsync<int>("sp_Medico_Bloqueo_Crear", new
        {
            UsuarioId = usuarioId,
            request.FechaHoraInicio,
            request.FechaHoraFin,
            Motivo = string.IsNullOrWhiteSpace(request.Motivo) ? null : request.Motivo.Trim()
        }, commandType: CommandType.StoredProcedure);
    }

    public async Task EliminarBloqueoAsync(int usuarioId, int bloqueoId)
    {
        await using var cn = factory.CreateConnection();
        await cn.ExecuteAsync("sp_Medico_Bloqueo_Eliminar", new { UsuarioId = usuarioId, BloqueoId = bloqueoId }, commandType: CommandType.StoredProcedure);
    }

    public async Task RegistrarAsistenciaAsync(int usuarioId, int citaId, byte estadoCitaId, string? observacion)
    {
        await using var cn = factory.CreateConnection();
        await cn.ExecuteAsync("sp_Medico_Cita_RegistrarAsistencia",
            new { UsuarioId = usuarioId, CitaId = citaId, EstadoCitaId = estadoCitaId, Observacion = observacion }, commandType: CommandType.StoredProcedure);
    }
}
