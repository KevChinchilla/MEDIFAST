using System.Globalization;
using MediFast.API.DTOs;
using MediFast.API.Interfaces;

namespace MediFast.API.Services;

public class CitaService(ICitaRepository citas, INotificacionService notificaciones) : ICitaService
{
    private static readonly CultureInfo CulturaCr = new("es-CR");

    public async Task<ResultadoCita> AgendarAsync(int pacienteId, int usuarioId, CrearCitaRequest request)
    {
        request.MotivoConsulta = string.IsNullOrWhiteSpace(request.MotivoConsulta) ? null : request.MotivoConsulta.Trim();
        var citaId = await citas.AgendarAsync(pacienteId, usuarioId, request);
        var enviado = await notificaciones.EnviarNotificacionCitaAsync(citaId, TiposNotificacion.ConfirmacionCita);
        return new ResultadoCita(citaId, enviado, request.FechaHoraInicio);
    }

    public async Task<ResultadoCita> ReprogramarAsync(int citaId, int? pacienteId, int usuarioId, DateTime nuevaFecha, bool esAdministrador)
    {
        // Se guarda la fecha anterior para ponerla en el correo
        var anterior = await citas.ObtenerDetalleAsync(citaId, pacienteId, esAdministrador);
        await citas.ReprogramarAsync(citaId, pacienteId, usuarioId, nuevaFecha, esAdministrador);

        var datos = new Dictionary<string, string?>
        {
            ["FECHA_ANTERIOR"] = anterior?.FechaHoraInicio.ToString("dd/MM/yyyy HH:mm", CulturaCr)
        };
        var enviado = await notificaciones.EnviarNotificacionCitaAsync(citaId, TiposNotificacion.ReprogramacionCita, datos);
        return new ResultadoCita(citaId, enviado, nuevaFecha);
    }

    public async Task<ResultadoCita> CancelarAsync(int citaId, int? pacienteId, int usuarioId, string? observacion, bool esAdministrador)
    {
        observacion = string.IsNullOrWhiteSpace(observacion) ? null : observacion.Trim();
        await citas.CancelarAsync(citaId, pacienteId, usuarioId, observacion, esAdministrador);

        var datos = new Dictionary<string, string?>
        {
            ["OBSERVACION"] = observacion ?? (esAdministrador ? "Cancelada por la administración de la clínica." : "Cancelada por el paciente.")
        };
        var enviado = await notificaciones.EnviarNotificacionCitaAsync(citaId, TiposNotificacion.CancelacionCita, datos);
        var detalle = await citas.ObtenerDatosNotificacionAsync(citaId);
        return new ResultadoCita(citaId, enviado, detalle?.FechaHoraInicio ?? DateTime.MinValue);
    }
}
