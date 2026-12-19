using System.ComponentModel.DataAnnotations;

namespace MediFast.API.DTOs;

public class CrearCitaRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un servicio válido.")]
    public int ServicioId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una clínica válida.")]
    public int ClinicaId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un médico válido.")]
    public int MedicoId { get; set; }
    [Required]
    public DateTime FechaHoraInicio { get; set; }
    [StringLength(250, ErrorMessage = "El motivo no puede superar 250 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string? MotivoConsulta { get; set; }
}

public class ReprogramarCitaRequest
{
    [Required]
    public DateTime NuevaFechaHoraInicio { get; set; }
}

public class CancelarCitaRequest
{
    [StringLength(250, ErrorMessage = "La observación no puede superar 250 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string? Observacion { get; set; }
}

public class CambiarEstadoCitaRequest
{
    [Range(4, 5, ErrorMessage = "Seleccione Atendida o No asistió.")]
    public byte EstadoCitaId { get; set; }

    [StringLength(250, ErrorMessage = "La observación no puede superar 250 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string? Observacion { get; set; }
}

public class CitaDto
{
    public int CitaId { get; set; }
    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFin { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string Servicio { get; set; } = string.Empty;
    public string Clinica { get; set; } = string.Empty;
    public string Medico { get; set; } = string.Empty;
    public string? MotivoConsulta { get; set; }
}

public class CitaDetalleDto : CitaDto
{
    public string? DireccionClinica { get; set; }
    public string? TelefonoClinica { get; set; }
}

public class CitaDetalleCompletoDto : CitaDetalleDto
{
    public int PacienteId { get; set; }
    public int MedicoId { get; set; }
    public int ClinicaId { get; set; }
    public int ServicioId { get; set; }
    public string? Paciente { get; set; }
    public string? CorreoPaciente { get; set; }
    public DateTime FechaCreacion { get; set; }
    public List<HistorialCitaDto> Historial { get; set; } = [];
}

public class HistorialCitaDto
{
    public long HistorialId { get; set; }
    public string? EstadoAnterior { get; set; }
    public string EstadoNuevo { get; set; } = string.Empty;
    public DateTime? FechaHoraAnterior { get; set; }
    public DateTime? FechaHoraNueva { get; set; }
    public string? Observacion { get; set; }
    public DateTime FechaCambio { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string RolUsuario { get; set; } = string.Empty;
}

public class CitaNotificacionDto
{
    public int CitaId { get; set; }
    public int UsuarioId { get; set; }
    public string Correo { get; set; } = string.Empty;
    public string NombrePaciente { get; set; } = string.Empty;
    public string Servicio { get; set; } = string.Empty;
    public string Medico { get; set; } = string.Empty;
    public string Clinica { get; set; } = string.Empty;
    public string? DireccionClinica { get; set; }
    public string? TelefonoClinica { get; set; }
    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFin { get; set; }
    public string Estado { get; set; } = string.Empty;
}

public record ResultadoCita(int CitaId, bool CorreoEnviado, DateTime FechaHoraInicio);
