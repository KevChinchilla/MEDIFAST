using MediFast.API.DTOs;

namespace MediFast.API.Interfaces;

public interface ICitaRepository
{
    Task<int> AgendarAsync(int pacienteId, int usuarioId, CrearCitaRequest request);
    Task<IEnumerable<CitaDto>> ListarPorPacienteAsync(int pacienteId);
    Task<CitaDetalleCompletoDto?> ObtenerDetalleAsync(int citaId, int? pacienteId, bool esAdministrador);
    Task<IEnumerable<HistorialCitaDto>> ObtenerHistorialAsync(int citaId, int? pacienteId, bool esAdministrador);
    Task<CitaNotificacionDto?> ObtenerDatosNotificacionAsync(int citaId);
    Task ReprogramarAsync(int citaId, int? pacienteId, int usuarioId, DateTime nuevaFecha, bool esAdministrador);
    Task CancelarAsync(int citaId, int? pacienteId, int usuarioId, string? observacion, bool esAdministrador);
    Task<IEnumerable<int>> ListarParaRecordatorioAsync(int horasAntes);
}
