using Dapper;
using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using System.Data;

namespace MediFast.API.Repositories;

public class AdminRepository(ISqlConnectionFactory factory) : IAdminRepository
{
    #region Utilidades

    private async Task<IEnumerable<T>> ListarAsync<T>(string sp, object? parametros = null)
    {
        await using var cn = factory.CreateConnection();
        return await cn.QueryAsync<T>(sp, parametros, commandType: CommandType.StoredProcedure);
    }

    private async Task<int> GuardarAsync(string sp, object parametros)
    {
        await using var cn = factory.CreateConnection();
        return await cn.ExecuteScalarAsync<int>(sp, parametros, commandType: CommandType.StoredProcedure);
    }

    private async Task EjecutarAsync(string sp, object parametros)
    {
        await using var cn = factory.CreateConnection();
        await cn.ExecuteAsync(sp, parametros, commandType: CommandType.StoredProcedure);
    }

    // Texto vacío -> NULL
    private static string? Limpio(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

    #endregion

    #region Panel y usuarios

    public async Task<AdminDashboardDto> ObtenerDashboardAsync()
    {
        await using var cn = factory.CreateConnection();
        using var resultados = await cn.QueryMultipleAsync("sp_Admin_Dashboard", commandType: CommandType.StoredProcedure);
        var dashboard = await resultados.ReadFirstOrDefaultAsync<AdminDashboardDto>() ?? new AdminDashboardDto();
        dashboard.CitasPorEstado = (await resultados.ReadAsync<ConteoEstadoDto>()).ToList();
        return dashboard;
    }

    public Task<IEnumerable<AdminUsuarioDto>> ListarUsuariosAsync() => ListarAsync<AdminUsuarioDto>("sp_Admin_Usuario_Listar");

    public Task CambiarEstadoUsuarioAsync(int usuarioId, bool activo, int adminUsuarioId) =>
        EjecutarAsync("sp_Admin_Usuario_CambiarEstado", new { UsuarioId = usuarioId, Activo = activo, AdminUsuarioId = adminUsuarioId });

    public Task AsignarRolAsync(int usuarioId, byte rolId, bool asignar, int adminUsuarioId) =>
        EjecutarAsync("sp_Admin_Usuario_AsignarRol", new { UsuarioId = usuarioId, RolId = rolId, Asignar = asignar, AdminUsuarioId = adminUsuarioId });

    #endregion

    #region Catálogos

    public Task<IEnumerable<AdminEspecialidadDto>> ListarEspecialidadesAsync() => ListarAsync<AdminEspecialidadDto>("sp_Admin_Especialidad_Listar");
    public Task<int> GuardarEspecialidadAsync(GuardarEspecialidadRequest r) =>
        GuardarAsync("sp_Admin_Especialidad_Guardar", new { r.EspecialidadId, Nombre = r.Nombre.Trim(), Descripcion = Limpio(r.Descripcion) });
    public Task CambiarEstadoEspecialidadAsync(short id, bool activo) =>
        EjecutarAsync("sp_Admin_Especialidad_CambiarEstado", new { EspecialidadId = id, Activo = activo });

    public Task<IEnumerable<AdminMedicoDto>> ListarMedicosAsync() => ListarAsync<AdminMedicoDto>("sp_Admin_Medico_Listar");
    public Task<int> GuardarMedicoAsync(GuardarMedicoRequest r) =>
        GuardarAsync("sp_Admin_Medico_Guardar", new
        {
            r.MedicoId, r.EspecialidadId, Nombre = r.Nombre.Trim(), Apellidos = r.Apellidos.Trim(),
            CodigoProfesional = r.CodigoProfesional.Trim().ToUpperInvariant(),
            CorreoContacto = Limpio(r.CorreoContacto)?.ToLowerInvariant(), Biografia = Limpio(r.Biografia)
        });
    public Task CambiarEstadoMedicoAsync(int id, bool activo) => EjecutarAsync("sp_Admin_Medico_CambiarEstado", new { MedicoId = id, Activo = activo });
    public Task VincularCuentaMedicoAsync(int medicoId, string correo, string? contrasenaHash) =>
        GuardarAsync("sp_Admin_Medico_VincularCuenta", new { MedicoId = medicoId, Correo = correo.Trim().ToLowerInvariant(), ContrasenaHash = contrasenaHash });
    public Task DesvincularCuentaMedicoAsync(int medicoId) => EjecutarAsync("sp_Admin_Medico_DesvincularCuenta", new { MedicoId = medicoId });

    public Task<IEnumerable<AdminClinicaDto>> ListarClinicasAsync() => ListarAsync<AdminClinicaDto>("sp_Admin_Clinica_Listar");
    public Task<int> GuardarClinicaAsync(GuardarClinicaRequest r) =>
        GuardarAsync("sp_Admin_Clinica_Guardar", new
        {
            r.ClinicaId, Nombre = r.Nombre.Trim(), r.Provincia, Canton = r.Canton.Trim(), DireccionExacta = r.DireccionExacta.Trim(),
            Telefono = Limpio(r.Telefono), UrlMapa = Limpio(r.UrlMapa)
        });
    public Task CambiarEstadoClinicaAsync(int id, bool activo) => EjecutarAsync("sp_Admin_Clinica_CambiarEstado", new { ClinicaId = id, Activo = activo });

    public Task<IEnumerable<AdminServicioDto>> ListarServiciosAsync() => ListarAsync<AdminServicioDto>("sp_Admin_Servicio_Listar");
    public Task<int> GuardarServicioAsync(GuardarServicioRequest r) =>
        GuardarAsync("sp_Admin_Servicio_Guardar", new
        {
            r.ServicioId, EspecialidadId = r.EspecialidadId is > 0 ? r.EspecialidadId : null, Nombre = r.Nombre.Trim(),
            Descripcion = Limpio(r.Descripcion), r.DuracionMinutos, r.PrecioReferencia
        });
    public Task CambiarEstadoServicioAsync(int id, bool activo) => EjecutarAsync("sp_Admin_Servicio_CambiarEstado", new { ServicioId = id, Activo = activo });

    public Task<IEnumerable<AdminPaqueteDto>> ListarPaquetesAsync() => ListarAsync<AdminPaqueteDto>("sp_Admin_Paquete_Listar");
    public Task<int> GuardarPaqueteAsync(GuardarPaqueteRequest r) =>
        GuardarAsync("sp_Admin_Paquete_Guardar", new
        {
            r.PaqueteId, Nombre = r.Nombre.Trim(), Descripcion = Limpio(r.Descripcion), r.PrecioReferencia,
            ServiciosIds = string.Join(',', r.ServiciosIds.Where(id => id > 0).Distinct())
        });
    public Task CambiarEstadoPaqueteAsync(int id, bool activo) => EjecutarAsync("sp_Admin_Paquete_CambiarEstado", new { PaqueteId = id, Activo = activo });

    public Task<IEnumerable<AdminHorarioDto>> ListarHorariosAsync() => ListarAsync<AdminHorarioDto>("sp_Admin_Horario_Listar");
    public Task<int> GuardarHorarioAsync(GuardarHorarioRequest r) =>
        GuardarAsync("sp_Admin_Horario_Guardar", new { r.HorarioId, r.MedicoId, r.ClinicaId, r.DiaSemana, r.HoraInicio, r.HoraFin });
    public Task CambiarEstadoHorarioAsync(int id, bool activo) => EjecutarAsync("sp_Admin_Horario_CambiarEstado", new { HorarioId = id, Activo = activo });

    #endregion

    #region Citas y auditoría

    public Task<IEnumerable<AdminCitaDto>> ListarCitasAsync(FiltroCitasAdmin f) =>
        ListarAsync<AdminCitaDto>("sp_Admin_Cita_Listar", new
        {
            Desde = f.Desde?.Date, Hasta = f.Hasta?.Date,
            ClinicaId = f.ClinicaId is > 0 ? f.ClinicaId : null,
            MedicoId = f.MedicoId is > 0 ? f.MedicoId : null,
            EstadoCitaId = f.EstadoCitaId is > 0 ? f.EstadoCitaId : null
        });

    public Task CambiarEstadoCitaAsync(int citaId, byte estadoCitaId, int usuarioId, string? observacion) =>
        EjecutarAsync("sp_Admin_Cita_CambiarEstado", new { CitaId = citaId, EstadoCitaId = estadoCitaId, UsuarioId = usuarioId, Observacion = Limpio(observacion) });

    public Task<IEnumerable<EstadoCitaDto>> ListarEstadosCitaAsync() => ListarAsync<EstadoCitaDto>("sp_EstadoCita_Listar");

    public Task<IEnumerable<NotificacionDto>> ListarNotificacionesAsync(int top) => ListarAsync<NotificacionDto>("sp_Admin_Notificacion_Listar", new { Top = Math.Clamp(top, 1, 500) });
    public Task<IEnumerable<RegistroErrorDto>> ListarErroresAsync(int top) => ListarAsync<RegistroErrorDto>("sp_Admin_Error_Listar", new { Top = Math.Clamp(top, 1, 500) });

    #endregion
}
