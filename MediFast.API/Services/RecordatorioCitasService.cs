using MediFast.API.Interfaces;
using MediFast.API.Options;
using Microsoft.Extensions.Options;

namespace MediFast.API.Services;

// Corre en segundo plano y manda un recordatorio por cita (una sola vez)
public class RecordatorioCitasService(
    IServiceScopeFactory scopeFactory,
    IOptions<RecordatorioOptions> opciones,
    ILogger<RecordatorioCitasService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = opciones.Value;
        if (!config.Habilitado)
        {
            logger.LogInformation("Recordatorios de cita deshabilitados por configuración.");
            return;
        }

        using var temporizador = new PeriodicTimer(TimeSpan.FromMinutes(Math.Max(1, config.IntervaloMinutos)));
        do
        {
            await EnviarPendientesAsync(config.HorasAntes, stoppingToken);
        }
        while (await temporizador.WaitForNextTickAsync(stoppingToken));
    }

    public async Task<int> EnviarPendientesAsync(int horasAntes, CancellationToken token = default)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var citas = scope.ServiceProvider.GetRequiredService<ICitaRepository>();
            var notificaciones = scope.ServiceProvider.GetRequiredService<INotificacionService>();

            var enviados = 0;
            foreach (var citaId in await citas.ListarParaRecordatorioAsync(horasAntes))
            {
                if (token.IsCancellationRequested) break;
                if (await notificaciones.EnviarNotificacionCitaAsync(citaId, TiposNotificacion.RecordatorioCita)) enviados++;
            }
            if (enviados > 0) logger.LogInformation("Recordatorios de cita enviados: {Cantidad}", enviados);
            return enviados;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "No fue posible procesar los recordatorios de cita.");
            return 0;
        }
    }
}
