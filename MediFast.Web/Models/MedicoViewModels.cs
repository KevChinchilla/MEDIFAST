using System.ComponentModel.DataAnnotations;

namespace MediFast.Web.Models;

public class MedicoPerfilViewModel
{
    public int MedicoId { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string CodigoProfesional { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;
}

public class MedicoResumenViewModel
{
    public int CitasHoy { get; set; }
    public int CitasProximos7Dias { get; set; }
    public int PendientesAsistencia { get; set; }
    public int AtendidasMes { get; set; }
    public int BloqueosProximos { get; set; }
}

public class AgendaCitaViewModel
{
    public int CitaId { get; set; }
    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFin { get; set; }
    public byte EstadoCitaId { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string Servicio { get; set; } = string.Empty;
    public string Clinica { get; set; } = string.Empty;
    public string Paciente { get; set; } = string.Empty;
    public string? CorreoPaciente { get; set; }
    public string? TelefonoPaciente { get; set; }
    public string? MotivoConsulta { get; set; }
    public bool Activa => EstadoCitaId is 1 or 2;
    public bool PuedeRegistrarAsistencia => Activa && FechaHoraInicio <= DateTime.Now;
}

public class MedicoPanelViewModel
{
    public MedicoPerfilViewModel Perfil { get; set; } = new();
    public MedicoResumenViewModel Resumen { get; set; } = new();
    public List<AgendaCitaViewModel> CitasHoy { get; set; } = [];
    public List<AgendaCitaViewModel> Proximas { get; set; } = [];
    public List<AgendaCitaViewModel> Pendientes { get; set; } = [];
}

public class MedicoAgendaViewModel
{
    [DataType(DataType.Date)]
    public DateTime? Desde { get; set; }
    [DataType(DataType.Date)]
    public DateTime? Hasta { get; set; }
    public byte? Estado { get; set; }
    public List<AgendaCitaViewModel> Citas { get; set; } = [];
}

public class BloqueoViewModel
{
    public int BloqueoId { get; set; }
    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFin { get; set; }
    public string? Motivo { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public class CrearBloqueoViewModel
{
    [Required(ErrorMessage = "Indique desde cuándo bloquea.")]
    public DateTime? FechaHoraInicio { get; set; }

    [Required(ErrorMessage = "Indique hasta cuándo bloquea.")]
    public DateTime? FechaHoraFin { get; set; }

    [StringLength(150, ErrorMessage = "El motivo no puede superar 150 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string? Motivo { get; set; }
}

public class TramoAgendaViewModel
{
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string? Detalle { get; set; }
    public int? CitaId { get; set; }
    public int? BloqueoId { get; set; }
}

public class DiaAgendaViewModel
{
    public DateTime Fecha { get; set; }
    public string? Clinica { get; set; }
    public List<TramoAgendaViewModel> Tramos { get; set; } = [];
    public int MinutosLibres { get; set; }
}

public class SemanaAgendaViewModel
{
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public List<DiaAgendaViewModel> Dias { get; set; } = [];
}

public class MedicoBloqueosViewModel
{
    public List<BloqueoViewModel> Bloqueos { get; set; } = [];
}
