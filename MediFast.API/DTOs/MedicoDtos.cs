using System.ComponentModel.DataAnnotations;

namespace MediFast.API.DTOs;

public class MedicoCuentaDto
{
    public int MedicoId { get; set; }
    public short EspecialidadId { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string CodigoProfesional { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public class MedicoResumenDto
{
    public int CitasHoy { get; set; }
    public int CitasProximos7Dias { get; set; }
    public int PendientesAsistencia { get; set; }
    public int AtendidasMes { get; set; }
    public int BloqueosProximos { get; set; }
}

public class AgendaCitaDto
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
}

public class FranjaMedicoDto
{
    public int HorarioId { get; set; }
    public int ClinicaId { get; set; }
    public string Clinica { get; set; } = string.Empty;
    public byte DiaSemana { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
}

public class BloqueoDto
{
    public int BloqueoId { get; set; }
    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFin { get; set; }
    public string? Motivo { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public class CrearBloqueoRequest
{
    [Required(ErrorMessage = "Indique el inicio del bloqueo.")]
    public DateTime FechaHoraInicio { get; set; }

    [Required(ErrorMessage = "Indique el final del bloqueo.")]
    public DateTime FechaHoraFin { get; set; }

    [StringLength(150, ErrorMessage = "El motivo no puede superar 150 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "El texto contiene caracteres no permitidos.")]
    public string? Motivo { get; set; }
}

// Un tramo del día en la vista semanal: Libre, Cita o Bloqueo
public class TramoAgendaDto
{
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string? Detalle { get; set; }
    public int? CitaId { get; set; }
    public int? BloqueoId { get; set; }
}

public class DiaAgendaDto
{
    public DateTime Fecha { get; set; }
    public string? Clinica { get; set; }
    public List<TramoAgendaDto> Tramos { get; set; } = [];
    public int MinutosLibres { get; set; }
}

public class SemanaAgendaDto
{
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public List<DiaAgendaDto> Dias { get; set; } = [];
}

public class VincularCuentaMedicoRequest
{
    [Required(ErrorMessage = "El correo es obligatorio."), EmailAddress(ErrorMessage = "Escriba un correo válido."), StringLength(150)]
    public string Correo { get; set; } = string.Empty;

    // Solo se usa si la cuenta no existe todavía
    [StringLength(64, MinimumLength = 8, ErrorMessage = "Use al menos 8 caracteres con mayúscula, minúscula y número.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,64}$", ErrorMessage = "Use al menos 8 caracteres con mayúscula, minúscula y número.")]
    public string? Contrasena { get; set; }
}
