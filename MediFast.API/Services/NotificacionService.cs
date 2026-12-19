using System.Globalization;
using MediFast.API.Interfaces;

namespace MediFast.API.Services;

public class NotificacionService(
    INotificacionRepository repository,
    ICitaRepository citas,
    IEmailService emailService,
    IPlantillaCorreoService plantillas,
    ILogger<NotificacionService> logger) : INotificacionService
{
    private const int MaximoIntentos = 3;
    private static readonly CultureInfo CulturaCr = new("es-CR");

    public async Task<bool> EnviarAsync(int usuarioId, int? citaId, string tipo, string correo, IReadOnlyDictionary<string, string?> datos)
    {
        CorreoGenerado correoGenerado;
        try
        {
            correoGenerado = plantillas.Construir(tipo, datos);
        }
        catch (Exception ex) when (ex is InvalidOperationException or FileNotFoundException)
        {
            // Si la plantilla falla se guarda como Fallida y la operación sigue
            logger.LogError(ex, "No fue posible construir la plantilla {Tipo}", tipo);
            var idFallida = await repository.RegistrarAsync(usuarioId, citaId, tipo, correo, tipo);
            await repository.ActualizarEstadoAsync(idFallida, "Fallida", Recortar(ex.Message));
            return false;
        }

        var id = await repository.RegistrarAsync(usuarioId, citaId, tipo, correo, correoGenerado.Asunto);
        string? ultimoError = null;

        for (var intento = 1; intento <= MaximoIntentos; intento++)
        {
            var resultado = await emailService.EnviarAsync(correo, correoGenerado.Asunto, correoGenerado.Html);
            if (resultado.Enviado)
            {
                await repository.ActualizarEstadoAsync(id, "Enviada", null);
                return true;
            }
            ultimoError = resultado.Error;
            // Sin credenciales no tiene sentido reintentar
            if (ultimoError?.StartsWith("SMTP no configurado", StringComparison.OrdinalIgnoreCase) == true)
                break;
        }

        await repository.ActualizarEstadoAsync(id, "Fallida", Recortar(ultimoError));
        return false;
    }

    public async Task<bool> EnviarNotificacionCitaAsync(int citaId, string tipo, IReadOnlyDictionary<string, string?>? datosAdicionales = null)
    {
        var cita = await citas.ObtenerDatosNotificacionAsync(citaId);
        if (cita is null)
        {
            logger.LogWarning("No se encontraron datos para notificar la cita {CitaId}", citaId);
            return false;
        }

        var datos = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
        {
            ["NOMBRE"] = cita.NombrePaciente,
            ["SERVICIO"] = cita.Servicio,
            ["MEDICO"] = cita.Medico,
            ["CLINICA"] = cita.Clinica,
            ["DIRECCION"] = cita.DireccionClinica,
            ["TELEFONO_CLINICA"] = cita.TelefonoClinica,
            ["FECHA"] = cita.FechaHoraInicio.ToString("dddd d 'de' MMMM 'de' yyyy", CulturaCr),
            ["HORA"] = cita.FechaHoraInicio.ToString("HH:mm", CulturaCr)
        };
        if (datosAdicionales is not null)
            foreach (var (clave, valor) in datosAdicionales)
                datos[clave] = valor;

        // El correo siempre va al paciente aunque el cambio lo haga el admin
        return await EnviarAsync(cita.UsuarioId, citaId, tipo, cita.Correo, datos);
    }

    private static string? Recortar(string? texto) => texto is { Length: > 500 } ? texto[..500] : texto;
}
