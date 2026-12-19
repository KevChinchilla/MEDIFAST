using System.ComponentModel.DataAnnotations;
namespace MediFast.Web.Models;

public class CitaViewModel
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

public class AgendarCitaViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un servicio válido."), Display(Name = "Servicio")] public int ServicioId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una clínica válida."), Display(Name = "Clínica")] public int ClinicaId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un médico válido."), Display(Name = "Médico")] public int MedicoId { get; set; }
    [Required(ErrorMessage = "Elija un horario disponible del calendario."), Display(Name = "Fecha y hora")] public DateTime? FechaHoraInicio { get; set; }
    [StringLength(250, ErrorMessage = "El motivo no puede superar 250 caracteres."), RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos."), Display(Name = "Motivo de consulta (opcional)")] public string? MotivoConsulta { get; set; }
    public List<ServicioViewModel> Servicios { get; set; } = [];
    public List<ClinicaViewModel> Clinicas { get; set; } = [];
    public List<MedicoViewModel> Medicos { get; set; } = [];
}

public class ReprogramarCitaViewModel
{
    public int CitaId { get; set; }
    [Required(ErrorMessage = "Elija un horario disponible del calendario."), Display(Name = "Nueva fecha y hora")] public DateTime? NuevaFechaHoraInicio { get; set; }
    public CitaDetalleViewModel? Cita { get; set; }
}

public class CitaDetalleViewModel : CitaViewModel
{
    public int PacienteId { get; set; }
    public int MedicoId { get; set; }
    public int ClinicaId { get; set; }
    public int ServicioId { get; set; }
    public string? DireccionClinica { get; set; }
    public string? TelefonoClinica { get; set; }
    public string? Paciente { get; set; }
    public string? CorreoPaciente { get; set; }
    public DateTime FechaCreacion { get; set; }
    public List<HistorialCitaViewModel> Historial { get; set; } = [];
    public bool EsActiva => Estado is "Agendada" or "Reprogramada";
    // El paciente puede cambiarla solo hasta 2 horas antes
    public bool PacientePuedeModificar => EsActiva && FechaHoraInicio > DateTime.Now.AddHours(2);
}

public class HistorialCitaViewModel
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


public class CalendarioCitasViewModel
{
    public DateTime Mes { get; set; }
    // "mes" o "semana"
    public string Vista { get; set; } = "mes";
    public DateTime InicioSemana { get; set; }
    public List<CitaViewModel> Citas { get; set; } = [];
}

public class HorarioDisponibleViewModel
{
    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFin { get; set; }
}

public class InicioViewModel
{
    public List<CitaViewModel> ProximasCitas { get; set; } = [];
}
