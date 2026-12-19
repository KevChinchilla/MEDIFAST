using System.ComponentModel.DataAnnotations;

namespace MediFast.Web.Models;

#region Panel y usuarios

public class AdminUsuarioViewModel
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

public class AdminDashboardViewModel
{
    public int UsuariosActivos { get; set; }
    public int Pacientes { get; set; }
    public int CitasFuturas { get; set; }
    public int CitasHoy { get; set; }
    public int MedicosActivos { get; set; }
    public int ClinicasActivas { get; set; }
    public int NotificacionesFallidas7Dias { get; set; }
    public int ErroresUltimos7Dias { get; set; }
    public List<ConteoEstadoViewModel> CitasPorEstado { get; set; } = [];
}

public class ConteoEstadoViewModel
{
    public string Estado { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}

public class MensajeResponse
{
    public string Mensaje { get; set; } = string.Empty;
    public int Id { get; set; }
    public int CitaId { get; set; }
    public bool CorreoEnviado { get; set; }
}

#endregion

#region Catálogos

public class AdminEspecialidadViewModel
{
    public short EspecialidadId { get; set; }
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(80, MinimumLength = 2, ErrorMessage = "Use entre 2 y 80 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string Nombre { get; set; } = string.Empty;
    [StringLength(300, ErrorMessage = "Máximo 300 caracteres."), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }
    public bool Activo { get; set; }
    public int MedicosActivos { get; set; }
}

public class AdminMedicoViewModel
{
    public int MedicoId { get; set; }
    [Range(1, short.MaxValue, ErrorMessage = "Seleccione una especialidad."), Display(Name = "Especialidad")]
    public short EspecialidadId { get; set; }
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(80, MinimumLength = 2, ErrorMessage = "Use entre 2 y 80 caracteres.")]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' -]+$", ErrorMessage = "Ingrese el nombre usando solo letras.")]
    public string Nombre { get; set; } = string.Empty;
    [Required(ErrorMessage = "Los apellidos son obligatorios."), StringLength(120, MinimumLength = 2, ErrorMessage = "Use entre 2 y 120 caracteres.")]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' -]+$", ErrorMessage = "Ingrese los apellidos usando solo letras.")]
    public string Apellidos { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    [Required(ErrorMessage = "El código profesional es obligatorio."), StringLength(20, MinimumLength = 3, ErrorMessage = "Use entre 3 y 20 caracteres.")]
    [RegularExpression(@"^[A-Za-z0-9-]+$", ErrorMessage = "El código solo admite letras, números y guion."), Display(Name = "Código profesional")]
    public string CodigoProfesional { get; set; } = string.Empty;
    [EmailAddress(ErrorMessage = "Escriba un correo válido, por ejemplo nombre@correo.com."), StringLength(150), Display(Name = "Correo de contacto")]
    public string? CorreoContacto { get; set; }
    [StringLength(500, ErrorMessage = "Máximo 500 caracteres."), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos."), Display(Name = "Reseña breve")]
    public string? Biografia { get; set; }
    public bool Activo { get; set; }
    public string Especialidad { get; set; } = string.Empty;
    public int CitasFuturas { get; set; }
    public int? UsuarioId { get; set; }
    public string? CorreoCuenta { get; set; }
}

public class AdminClinicaViewModel
{
    public int ClinicaId { get; set; }
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(120, MinimumLength = 2, ErrorMessage = "Use entre 2 y 120 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string Nombre { get; set; } = string.Empty;
    [Required(ErrorMessage = "Seleccione una provincia.")]
    public string Provincia { get; set; } = string.Empty;
    [Required(ErrorMessage = "El cantón es obligatorio."), StringLength(60, MinimumLength = 2, ErrorMessage = "Use entre 2 y 60 caracteres."), Display(Name = "Cantón")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string Canton { get; set; } = string.Empty;
    [Required(ErrorMessage = "La dirección es obligatoria."), StringLength(250, MinimumLength = 5, ErrorMessage = "Use entre 5 y 250 caracteres."), Display(Name = "Dirección exacta")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string DireccionExacta { get; set; } = string.Empty;
    [RegularExpression(@"^(\d{4}-?\d{4})?$", ErrorMessage = "Escriba un teléfono de 8 dígitos, por ejemplo 2222-3333."), Display(Name = "Teléfono")]
    public string? Telefono { get; set; }
    [Url(ErrorMessage = "Escriba un enlace válido que empiece con http:// o https://."), StringLength(400), Display(Name = "Enlace al mapa")]
    public string? UrlMapa { get; set; }
    public bool Activo { get; set; }
    public int CitasFuturas { get; set; }

    public static readonly string[] Provincias = ["San José", "Alajuela", "Cartago", "Heredia", "Guanacaste", "Puntarenas", "Limón"];
}

public class AdminServicioViewModel
{
    public int ServicioId { get; set; }
    [Display(Name = "Especialidad (opcional)")]
    public short? EspecialidadId { get; set; }
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(120, MinimumLength = 2, ErrorMessage = "Use entre 2 y 120 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string Nombre { get; set; } = string.Empty;
    [StringLength(500, ErrorMessage = "Máximo 500 caracteres."), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos."), Display(Name = "Descripción")]
    public string? Descripcion { get; set; }
    [Range(10, 240, ErrorMessage = "La duración debe estar entre 10 y 240 minutos."), Display(Name = "Duración (minutos)")]
    public short DuracionMinutos { get; set; } = 30;
    [Range(0, 99999999.99, ErrorMessage = "El precio debe ser mayor o igual a 0."), Display(Name = "Precio de referencia (₡)")]
    public decimal? PrecioReferencia { get; set; }
    public bool Activo { get; set; }
    public string? Especialidad { get; set; }
    public int CitasFuturas { get; set; }
}

public class AdminPaqueteViewModel
{
    public int PaqueteId { get; set; }
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(120, MinimumLength = 2, ErrorMessage = "Use entre 2 y 120 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string Nombre { get; set; } = string.Empty;
    [StringLength(500, ErrorMessage = "Máximo 500 caracteres."), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos."), Display(Name = "Descripción")]
    public string? Descripcion { get; set; }
    [Range(0, 99999999.99, ErrorMessage = "El precio debe ser mayor o igual a 0."), Display(Name = "Precio de referencia (₡)")]
    public decimal PrecioReferencia { get; set; }
    public bool Activo { get; set; }
    public string? ServiciosIds { get; set; }
    public string? ServiciosIncluidos { get; set; }
    [Display(Name = "Servicios incluidos")]
    public List<int> ServiciosSeleccionados { get; set; } = [];
}

public class AdminHorarioViewModel
{
    public int HorarioId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un médico."), Display(Name = "Médico")]
    public int MedicoId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una clínica."), Display(Name = "Clínica")]
    public int ClinicaId { get; set; }
    [Range(1, 7, ErrorMessage = "Seleccione un día de la semana."), Display(Name = "Día")]
    public byte DiaSemana { get; set; }
    [Required(ErrorMessage = "Indique la hora de inicio."), Display(Name = "Hora de inicio")]
    public TimeSpan HoraInicio { get; set; } = new(8, 0, 0);
    [Required(ErrorMessage = "Indique la hora de fin."), Display(Name = "Hora de fin")]
    public TimeSpan HoraFin { get; set; } = new(16, 0, 0);
    public bool Activo { get; set; }
    public string Medico { get; set; } = string.Empty;
    public string Clinica { get; set; } = string.Empty;

    public static string NombreDia(byte dia) => dia switch
    {
        1 => "Lunes", 2 => "Martes", 3 => "Miércoles", 4 => "Jueves", 5 => "Viernes", 6 => "Sábado", 7 => "Domingo", _ => "-"
    };
}

public class CatalogoAdminPagina<T>
{
    public List<T> Registros { get; set; } = [];
    public List<AdminEspecialidadViewModel> Especialidades { get; set; } = [];
    public List<AdminMedicoViewModel> Medicos { get; set; } = [];
    public List<AdminClinicaViewModel> Clinicas { get; set; } = [];
    public List<AdminServicioViewModel> Servicios { get; set; } = [];
}

#endregion

#region Citas y auditoría

public class AdminCitaViewModel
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
    public bool EsActiva => EstadoCitaId is 1 or 2;
}

public class FiltroCitasAdminViewModel
{
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public int? ClinicaId { get; set; }
    public int? MedicoId { get; set; }
    public byte? EstadoCitaId { get; set; }
}

public class AdminCitasPagina
{
    public FiltroCitasAdminViewModel Filtro { get; set; } = new();
    public List<AdminCitaViewModel> Citas { get; set; } = [];
    public List<ClinicaViewModel> Clinicas { get; set; } = [];
    public List<MedicoViewModel> Medicos { get; set; } = [];
    public List<EstadoCitaViewModel> Estados { get; set; } = [];
}

public class EstadoCitaViewModel
{
    public byte EstadoCitaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool EsActiva { get; set; }
}

public class NotificacionViewModel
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

public class RegistroErrorViewModel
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

public class AuditoriaViewModel
{
    public List<NotificacionViewModel> Notificaciones { get; set; } = [];
    public List<RegistroErrorViewModel> Errores { get; set; } = [];
}

#endregion
