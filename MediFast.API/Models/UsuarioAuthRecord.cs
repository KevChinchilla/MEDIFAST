namespace MediFast.API.Models;

public class UsuarioAuthRecord
{
    public int UsuarioId { get; set; }
    public int? PacienteId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string ContrasenaHash { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public byte IntentosFallidos { get; set; }
    public DateTime? BloqueadoHasta { get; set; }
    public string Roles { get; set; } = string.Empty;
}
