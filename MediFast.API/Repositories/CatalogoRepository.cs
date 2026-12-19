using Dapper;
using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using System.Data;

namespace MediFast.API.Repositories;

public class CatalogoRepository(ISqlConnectionFactory factory) : ICatalogoRepository
{
    private async Task<IEnumerable<T>> QueryAsync<T>(string sp, object? p = null)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryAsync<T>(sp, p, commandType: CommandType.StoredProcedure);
    }

    public Task<IEnumerable<ServicioDto>> ListarServiciosAsync() => QueryAsync<ServicioDto>("sp_Servicio_Listar");
    public Task<IEnumerable<ClinicaDto>> ListarClinicasAsync() => QueryAsync<ClinicaDto>("sp_Clinica_Listar");
    public Task<IEnumerable<EspecialidadDto>> ListarEspecialidadesAsync() => QueryAsync<EspecialidadDto>("sp_Especialidad_Listar");
    public Task<IEnumerable<PaqueteDto>> ListarPaquetesAsync() => QueryAsync<PaqueteDto>("sp_Paquete_Listar");
    public Task<IEnumerable<MedicoDto>> ListarMedicosAsync(short? especialidadId = null, int? clinicaId = null) =>
        QueryAsync<MedicoDto>("sp_Medico_Listar", new { EspecialidadId = especialidadId, ClinicaId = clinicaId });
    public Task<IEnumerable<HorarioDto>> ListarHorariosAsync(int? medicoId = null, int? clinicaId = null) =>
        QueryAsync<HorarioDto>("sp_Horario_Listar", new { MedicoId = medicoId, ClinicaId = clinicaId });
    public Task<IEnumerable<DisponibilidadDto>> ConsultarDisponibilidadAsync(int medicoId, int clinicaId, int servicioId, DateTime desde, DateTime hasta) =>
        QueryAsync<DisponibilidadDto>("sp_Disponibilidad_Consultar", new { MedicoId = medicoId, ClinicaId = clinicaId, ServicioId = servicioId, Desde = desde, Hasta = hasta });
}
