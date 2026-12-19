namespace MediFast.Web.Models;
public class ServicioViewModel { public int ServicioId { get; set; } public short? EspecialidadId { get; set; } public string Nombre { get; set; } = string.Empty; public string? Descripcion { get; set; } public short DuracionMinutos { get; set; } public decimal? PrecioReferencia { get; set; } public string? Especialidad { get; set; } }
public class ClinicaViewModel { public int ClinicaId { get; set; } public string Nombre { get; set; } = string.Empty; public string Provincia { get; set; } = string.Empty; public string Canton { get; set; } = string.Empty; public string DireccionExacta { get; set; } = string.Empty; public string? Telefono { get; set; } public string? UrlMapa { get; set; } }
public class MedicoViewModel { public int MedicoId { get; set; } public short EspecialidadId { get; set; } public string NombreCompleto { get; set; } = string.Empty; public string CodigoProfesional { get; set; } = string.Empty; public string Especialidad { get; set; } = string.Empty; public string? CorreoContacto { get; set; } public string? Biografia { get; set; } }
public class PaqueteViewModel { public int PaqueteId { get; set; } public string Nombre { get; set; } = string.Empty; public string? Descripcion { get; set; } public decimal PrecioReferencia { get; set; } public string? ServiciosIncluidos { get; set; } }

public class HorarioViewModel
{
    public int HorarioId { get; set; }
    public int MedicoId { get; set; }
    public int ClinicaId { get; set; }
    public byte DiaSemana { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public string Medico { get; set; } = string.Empty;
    public string Clinica { get; set; } = string.Empty;
}

public class MedicoPublicoViewModel
{
    public MedicoViewModel Medico { get; set; } = new();
    public List<HorarioViewModel> Horarios { get; set; } = [];
    public IEnumerable<string> Clinicas => Horarios.Select(h => h.Clinica).Distinct();
}
