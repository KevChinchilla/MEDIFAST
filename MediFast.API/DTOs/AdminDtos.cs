using System.ComponentModel.DataAnnotations;

namespace MediFast.API.DTOs;

#region Usuarios y panel

public class AdminUsuarioDto
{
    public int UsuarioId { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public bool Activo { get; set; }
    public string Roles { get; set; } = string.Empty;
    public bool EsPaciente { get; set; }
    public bool EsAdministrador { get; set; }
    public bool EsMedico { get; set; }
    public bool TienePerfilPaciente { get; set; }
    public DateTime? BloqueadoHasta { get; set; }
    public DateTime FechaRegistro { get; set; }
    public DateTime? UltimoAcceso { get; set; }
}

public class AdminDashboardDto
{
    public int UsuariosActivos { get; set; }
    public int Pacientes { get; set; }
    public int CitasFuturas { get; set; }
    public int CitasHoy { get; set; }
    public int MedicosActivos { get; set; }
    public int ClinicasActivas { get; set; }
    public int NotificacionesFallidas7Dias { get; set; }
    public int ErroresUltimos7Dias { get; set; }
    public List<ConteoEstadoDto> CitasPorEstado { get; set; } = [];
}

public class ConteoEstadoDto
{
    public string Estado { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}

public class CambiarEstadoRequest
{
    public bool Activo { get; set; }
}

public class AsignarRolRequest
{
    [Range(1, 2, ErrorMessage = "Seleccione un rol válido.")]
    public byte RolId { get; set; }
    public bool Asignar { get; set; }
}

#endregion

#region Catálogos

public class AdminEspecialidadDto
{
    public short EspecialidadId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; }
    public int MedicosActivos { get; set; }
}

public class GuardarEspecialidadRequest
{
    public short? EspecialidadId { get; set; }
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(80, MinimumLength = 2)]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string Nombre { get; set; } = string.Empty;
    [StringLength(300), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string? Descripcion { get; set; }
}

public class AdminMedicoDto
{
    public int MedicoId { get; set; }
    public short EspecialidadId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string CodigoProfesional { get; set; } = string.Empty;
    public string? CorreoContacto { get; set; }
    public string? Biografia { get; set; }
    public bool Activo { get; set; }
    public string Especialidad { get; set; } = string.Empty;
    public int CitasFuturas { get; set; }
    public int? UsuarioId { get; set; }
    public string? CorreoCuenta { get; set; }
}

public class GuardarMedicoRequest
{
    public int? MedicoId { get; set; }
    [Range(1, short.MaxValue, ErrorMessage = "Seleccione una especialidad.")]
    public short EspecialidadId { get; set; }
    [Required, StringLength(80, MinimumLength = 2)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' -]+$", ErrorMessage = "Ingrese el nombre usando solo letras.")]
    public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(120, MinimumLength = 2)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' -]+$", ErrorMessage = "Ingrese los apellidos usando solo letras.")]
    public string Apellidos { get; set; } = string.Empty;
    [Required, StringLength(20, MinimumLength = 3)]
    [RegularExpression(@"^[A-Za-z0-9-]+$", ErrorMessage = "El código solo admite letras, números y guion.")]
    public string CodigoProfesional { get; set; } = string.Empty;
    [EmailAddress(ErrorMessage = "Escriba un correo válido."), StringLength(150)]
    public string? CorreoContacto { get; set; }
    [StringLength(500), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string? Biografia { get; set; }
}

public class AdminClinicaDto
{
    public int ClinicaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Provincia { get; set; } = string.Empty;
    public string Canton { get; set; } = string.Empty;
    public string DireccionExacta { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? UrlMapa { get; set; }
    public bool Activo { get; set; }
    public int CitasFuturas { get; set; }
}

public class GuardarClinicaRequest
{
    public int? ClinicaId { get; set; }
    [Required, StringLength(120, MinimumLength = 2), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string Nombre { get; set; } = string.Empty;
    [Required(ErrorMessage = "Seleccione una provincia.")]
    public string Provincia { get; set; } = string.Empty;
    [Required, StringLength(60, MinimumLength = 2), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string Canton { get; set; } = string.Empty;
    [Required, StringLength(250, MinimumLength = 5), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string DireccionExacta { get; set; } = string.Empty;
    [RegularExpression(@"^(\d{4}-?\d{4})?$", ErrorMessage = "Escriba un teléfono de 8 dígitos, por ejemplo 2222-3333.")]
    public string? Telefono { get; set; }
    [Url(ErrorMessage = "Escriba un enlace válido que empiece con http:// o https://."), StringLength(400)]
    public string? UrlMapa { get; set; }
}

public class AdminServicioDto
{
    public int ServicioId { get; set; }
    public short? EspecialidadId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public short DuracionMinutos { get; set; }
    public decimal? PrecioReferencia { get; set; }
    public bool Activo { get; set; }
    public string? Especialidad { get; set; }
    public int CitasFuturas { get; set; }
}

public class GuardarServicioRequest
{
    public int? ServicioId { get; set; }
    public short? EspecialidadId { get; set; }
    [Required, StringLength(120, MinimumLength = 2), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string Nombre { get; set; } = string.Empty;
    [StringLength(500), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string? Descripcion { get; set; }
    [Range(10, 240, ErrorMessage = "La duración debe estar entre 10 y 240 minutos.")]
    public short DuracionMinutos { get; set; }
    [Range(0, 99999999.99, ErrorMessage = "Revise el precio o la duración.")]
    public decimal? PrecioReferencia { get; set; }
}

public class AdminPaqueteDto
{
    public int PaqueteId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal PrecioReferencia { get; set; }
    public bool Activo { get; set; }
    public string? ServiciosIds { get; set; }
    public string? ServiciosIncluidos { get; set; }
}

public class GuardarPaqueteRequest
{
    public int? PaqueteId { get; set; }
    [Required, StringLength(120, MinimumLength = 2), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string Nombre { get; set; } = string.Empty;
    [StringLength(500), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string? Descripcion { get; set; }
    [Range(0, 99999999.99, ErrorMessage = "Revise el precio o la duración.")]
    public decimal PrecioReferencia { get; set; }
    public List<int> ServiciosIds { get; set; } = [];
}

public class AdminHorarioDto
{
    public int HorarioId { get; set; }
    public int MedicoId { get; set; }
    public int ClinicaId { get; set; }
    public byte DiaSemana { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public bool Activo { get; set; }
    public string Medico { get; set; } = string.Empty;
    public string Clinica { get; set; } = string.Empty;
}

public class GuardarHorarioRequest
{
    public int? HorarioId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un médico.")]
    public int MedicoId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una clínica.")]
    public int ClinicaId { get; set; }
    [Range(1, 7, ErrorMessage = "Seleccione un día de la semana.")]
    public byte DiaSemana { get; set; }
    [Required]
    public TimeSpan HoraInicio { get; set; }
    [Required]
    public TimeSpan HoraFin { get; set; }
}

#endregion

#region Citas y auditoría

public class AdminCitaDto
{
    public int CitaId { get; set; }
    public int MedicoId { get; set; }
    public int ClinicaId { get; set; }
    public int ServicioId { get; set; }
    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFin { get; set; }
    public byte EstadoCitaId { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string Servicio { get; set; } = string.Empty;
    public string Clinica { get; set; } = string.Empty;
    public string Medico { get; set; } = string.Empty;
    public string Paciente { get; set; } = string.Empty;
    public string CorreoPaciente { get; set; } = string.Empty;
    public string? MotivoConsulta { get; set; }
}

public class FiltroCitasAdmin
{
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public int? ClinicaId { get; set; }
    public int? MedicoId { get; set; }
    public byte? EstadoCitaId { get; set; }
}

public class EstadoCitaDto
{
    public byte EstadoCitaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool EsActiva { get; set; }
}

public class NotificacionDto
{
    public long NotificacionId { get; set; }
    public int? CitaId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string CorreoDestino { get; set; } = string.Empty;
    public string Asunto { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public byte Intentos { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaEnvio { get; set; }
    public string? DetalleError { get; set; }
}

public class RegistroErrorDto
{
    public long ErrorId { get; set; }
    public DateTime FechaHoraUtc { get; set; }
    public string Aplicacion { get; set; } = string.Empty;
    public Guid CorrelacionId { get; set; }
    public int? UsuarioId { get; set; }
    public string? MetodoHttp { get; set; }
    public string? Ruta { get; set; }
    public short? CodigoEstado { get; set; }
    public string TipoExcepcion { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
}

#endregion
