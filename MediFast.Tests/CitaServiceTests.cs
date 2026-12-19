using MediFast.API.DTOs;
using MediFast.API.Services;
using Xunit;

namespace MediFast.Tests;

public class CitaServiceTests
{
    [Fact]
    public async Task Agendar_LimpiaMotivoYEnviaConfirmacion()
    {
        var citas = new CitaRepositoryFalso();
        var notificaciones = new NotificacionServiceFalso();
        var fecha = new DateTime(2027, 1, 4, 9, 0, 0);

        var r = await new CitaService(citas, notificaciones).AgendarAsync(1, 2, new CrearCitaRequest { FechaHoraInicio = fecha, MotivoConsulta = "   " });

        Assert.Equal(77, r.CitaId);
        Assert.Null(citas.UltimaAgendada!.MotivoConsulta);
        Assert.Equal(TiposNotificacion.ConfirmacionCita, notificaciones.DeCita.Single().Tipo);
        Assert.True(r.CorreoEnviado);
    }

    [Fact]
    public async Task Reprogramar_IncluyeFechaAnteriorEnElCorreo()
    {
        var citas = new CitaRepositoryFalso { Detalle = new CitaDetalleCompletoDto { FechaHoraInicio = new DateTime(2027, 1, 4, 9, 0, 0) } };
        var notificaciones = new NotificacionServiceFalso();

        await new CitaService(citas, notificaciones).ReprogramarAsync(5, null, 1, new DateTime(2027, 1, 6, 10, 0, 0), true);

        var envio = notificaciones.DeCita.Single();
        Assert.Equal(TiposNotificacion.ReprogramacionCita, envio.Tipo);
        Assert.Equal("04/01/2027 09:00", envio.Datos!["FECHA_ANTERIOR"]);
    }

    [Fact]
    public async Task CancelarComoAdministradorSinMotivo_UsaObservacionPredeterminada()
    {
        var citas = new CitaRepositoryFalso();
        var notificaciones = new NotificacionServiceFalso { Resultado = false };

        var r = await new CitaService(citas, notificaciones).CancelarAsync(5, null, 1, "  ", true);

        Assert.Null(citas.UltimaObservacion);
        Assert.Contains("administración", notificaciones.DeCita.Single().Datos!["OBSERVACION"]);
        Assert.False(r.CorreoEnviado);
    }
}
