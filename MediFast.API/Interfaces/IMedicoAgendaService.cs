using MediFast.API.DTOs;

namespace MediFast.API.Interfaces;

// Arma la semana del médico juntando sus franjas, citas y bloqueos
public interface IMedicoAgendaService
{
    Task<SemanaAgendaDto> ObtenerSemanaAsync(int usuarioId, DateTime? desde);
}
