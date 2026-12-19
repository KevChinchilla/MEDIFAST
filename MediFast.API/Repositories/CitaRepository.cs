using Dapper;
using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using System.Data;

namespace MediFast.API.Repositories;

public class CitaRepository(ISqlConnectionFactory factory) : ICitaRepository
{
    public async Task<int> AgendarAsync(int pacienteId, int usuarioId, CrearCitaRequest request)
    {
        await using var cn = factory.CreateConnection();
        return await cn.ExecuteScalarAsync<int>("sp_Cita_Agendar", new
        {
            PacienteId = pacienteId,
            UsuarioId = usuarioId,
            request.MedicoId,
            request.ClinicaId,
            request.ServicioId,
            request.FechaHoraInicio,
            request.MotivoConsulta
        }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<CitaDto>> ListarPorPacienteAsync(int pacienteId)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryAsync<CitaDto>("sp_Cita_ListarPorPaciente", new { PacienteId = pacienteId }, commandType: CommandType.StoredProcedure);
    }

    public async Task<CitaDetalleCompletoDto?> ObtenerDetalleAsync(int citaId, int? pacienteId, bool esAdministrador)
    {
        await using var cn = factory.CreateConnection();
        var detalle = await cn.QueryFirstOrDefaultAsync<CitaDetalleCompletoDto>("sp_Cita_ObtenerDetalle",
            new { CitaId = citaId, PacienteId = pacienteId, EsAdministrador = esAdministrador }, commandType: CommandType.StoredProcedure);
        if (detalle is null) return null;

        detalle.Historial = (await ObtenerHistorialAsync(citaId, pacienteId, esAdministrador)).ToList();
        return detalle;
    }

    public async Task<IEnumerable<HistorialCitaDto>> ObtenerHistorialAsync(int citaId, int? pacienteId, bool esAdministrador)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryAsync<HistorialCitaDto>("sp_Cita_ObtenerHistorial",
            new { CitaId = citaId, PacienteId = pacienteId, EsAdministrador = esAdministrador }, commandType: CommandType.StoredProcedure);
    }

    public async Task<CitaNotificacionDto?> ObtenerDatosNotificacionAsync(int citaId)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryFirstOrDefaultAsync<CitaNotificacionDto>("sp_Cita_ObtenerDatosNotificacion", new { CitaId = citaId }, commandType: CommandType.StoredProcedure);
    }

    public async Task ReprogramarAsync(int citaId, int? pacienteId, int usuarioId, DateTime nuevaFecha, bool esAdministrador)
    {
        await using var cn = factory.CreateConnection();
        await cn.ExecuteAsync("sp_Cita_Reprogramar", new { CitaId = citaId, PacienteId = pacienteId, UsuarioId = usuarioId, NuevaFechaHoraInicio = nuevaFecha, EsAdministrador = esAdministrador }, commandType: CommandType.StoredProcedure);
    }

    public async Task CancelarAsync(int citaId, int? pacienteId, int usuarioId, string? observacion, bool esAdministrador)
    {
        await using var cn = factory.CreateConnection();
        await cn.ExecuteAsync("sp_Cita_Cancelar", new { CitaId = citaId, PacienteId = pacienteId, UsuarioId = usuarioId, Observacion = observacion, EsAdministrador = esAdministrador }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<int>> ListarParaRecordatorioAsync(int horasAntes)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryAsync<int>("sp_Cita_ListarParaRecordatorio", new { HorasAntes = horasAntes }, commandType: CommandType.StoredProcedure);
    }
}
