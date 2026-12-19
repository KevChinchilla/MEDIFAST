namespace MediFast.API.Models;

public class RecuperacionRecord
{
    public long SolicitudId { get; set; }
    public int UsuarioId { get; set; }
    public string Correo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
}
