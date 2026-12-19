using MediFast.API.DTOs;

namespace MediFast.API.Interfaces;

// Hace la operación de la cita y después envía el correo al paciente
public interface ICitaService
{
    Task<ResultadoCita> AgendarAsync(int pacienteId, int usuarioId, CrearCitaRequest request);
    Task<ResultadoCita> ReprogramarAsync(int citaId, int? pacienteId, int usuarioId, DateTime nuevaFecha, bool esAdministrador);
    Task<ResultadoCita> CancelarAsync(int citaId, int? pacienteId, int usuarioId, string? observacion, bool esAdministrador);
}
