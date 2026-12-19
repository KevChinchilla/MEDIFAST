namespace MediFast.API.Interfaces;

// Guarda la notificación, envía el correo (hasta 3 intentos) y deja el estado Enviada o Fallida
public interface INotificacionService
{
    Task<bool> EnviarAsync(int usuarioId, int? citaId, string tipo, string correo, IReadOnlyDictionary<string, string?> datos);

    Task<bool> EnviarNotificacionCitaAsync(int citaId, string tipo, IReadOnlyDictionary<string, string?>? datosAdicionales = null);
}
