namespace MediFast.API.Interfaces;

public interface INotificacionRepository
{
    Task<long> RegistrarAsync(int usuarioId, int? citaId, string tipo, string correo, string asunto);
    Task ActualizarEstadoAsync(long notificacionId, string estado, string? detalleError);
}
