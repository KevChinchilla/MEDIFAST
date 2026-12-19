using MediFast.API.DTOs;

namespace MediFast.API.Interfaces;

public interface IAdminRepository
{
    Task<AdminDashboardDto> ObtenerDashboardAsync();

    Task<IEnumerable<AdminUsuarioDto>> ListarUsuariosAsync();
    Task CambiarEstadoUsuarioAsync(int usuarioId, bool activo, int adminUsuarioId);
    Task AsignarRolAsync(int usuarioId, byte rolId, bool asignar, int adminUsuarioId);

    Task<IEnumerable<AdminEspecialidadDto>> ListarEspecialidadesAsync();
    Task<int> GuardarEspecialidadAsync(GuardarEspecialidadRequest request);
    Task CambiarEstadoEspecialidadAsync(short id, bool activo);

    Task<IEnumerable<AdminMedicoDto>> ListarMedicosAsync();
    Task<int> GuardarMedicoAsync(GuardarMedicoRequest request);
    Task CambiarEstadoMedicoAsync(int id, bool activo);
    Task VincularCuentaMedicoAsync(int medicoId, string correo, string? contrasenaHash);
    Task DesvincularCuentaMedicoAsync(int medicoId);

    Task<IEnumerable<AdminClinicaDto>> ListarClinicasAsync();
    Task<int> GuardarClinicaAsync(GuardarClinicaRequest request);
    Task CambiarEstadoClinicaAsync(int id, bool activo);

    Task<IEnumerable<AdminServicioDto>> ListarServiciosAsync();
    Task<int> GuardarServicioAsync(GuardarServicioRequest request);
    Task CambiarEstadoServicioAsync(int id, bool activo);

    Task<IEnumerable<AdminPaqueteDto>> ListarPaquetesAsync();
    Task<int> GuardarPaqueteAsync(GuardarPaqueteRequest request);
    Task CambiarEstadoPaqueteAsync(int id, bool activo);

    Task<IEnumerable<AdminHorarioDto>> ListarHorariosAsync();
    Task<int> GuardarHorarioAsync(GuardarHorarioRequest request);
    Task CambiarEstadoHorarioAsync(int id, bool activo);

    Task<IEnumerable<AdminCitaDto>> ListarCitasAsync(FiltroCitasAdmin filtro);
    Task CambiarEstadoCitaAsync(int citaId, byte estadoCitaId, int usuarioId, string? observacion);
    Task<IEnumerable<EstadoCitaDto>> ListarEstadosCitaAsync();

    Task<IEnumerable<NotificacionDto>> ListarNotificacionesAsync(int top);
    Task<IEnumerable<RegistroErrorDto>> ListarErroresAsync(int top);
}
