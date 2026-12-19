using MediFast.API.DTOs;

namespace MediFast.API.Interfaces;

public interface ICatalogoRepository
{
    Task<IEnumerable<ServicioDto>> ListarServiciosAsync();
    Task<IEnumerable<ClinicaDto>> ListarClinicasAsync();
    Task<IEnumerable<MedicoDto>> ListarMedicosAsync(short? especialidadId = null, int? clinicaId = null);
    Task<IEnumerable<EspecialidadDto>> ListarEspecialidadesAsync();
    Task<IEnumerable<PaqueteDto>> ListarPaquetesAsync();
    Task<IEnumerable<HorarioDto>> ListarHorariosAsync(int? medicoId = null, int? clinicaId = null);
    Task<IEnumerable<DisponibilidadDto>> ConsultarDisponibilidadAsync(int medicoId, int clinicaId, int servicioId, DateTime desde, DateTime hasta);
}
