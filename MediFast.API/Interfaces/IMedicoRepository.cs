using MediFast.API.DTOs;

namespace MediFast.API.Interfaces;

public interface IMedicoRepository
{
    Task<MedicoCuentaDto?> ObtenerPorUsuarioAsync(int usuarioId);
    Task<MedicoResumenDto> ObtenerResumenAsync(int usuarioId);
    Task<IEnumerable<AgendaCitaDto>> ListarAgendaAsync(int usuarioId, DateTime desde, DateTime hasta, byte? estadoCitaId);
    Task<IEnumerable<FranjaMedicoDto>> ListarHorarioAsync(int usuarioId);
    Task<IEnumerable<BloqueoDto>> ListarBloqueosAsync(int usuarioId, DateTime? desde, DateTime? hasta);
    Task<int> CrearBloqueoAsync(int usuarioId, CrearBloqueoRequest request);
    Task EliminarBloqueoAsync(int usuarioId, int bloqueoId);
    Task RegistrarAsistenciaAsync(int usuarioId, int citaId, byte estadoCitaId, string? observacion);
}
