using MediFast.API.DTOs;
using MediFast.API.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace MediFast.Tests;

public class NotificacionServiceTests
{
    private static readonly Dictionary<string, string?> SinDatos = new();

    private static NotificacionService Crear(NotificacionRepositoryFalso repo, EmailServiceFalso email, CitaRepositoryFalso? citas = null, PlantillaFalsa? plantillas = null) =>
        new(repo, citas ?? new CitaRepositoryFalso(), email, plantillas ?? new PlantillaFalsa(), NullLogger<NotificacionService>.Instance);

    [Fact]
    public async Task EnvioExitoso_QuedaComoEnviada()
    {
        var repo = new NotificacionRepositoryFalso();
        var resultado = await Crear(repo, new EmailServiceFalso((true, null))).EnviarAsync(1, null, "CambioContrasena", "a@b.com", SinDatos);

        Assert.True(resultado);
        Assert.Single(repo.Registradas);
        Assert.Equal("Enviada", repo.Estados.Single().Estado);
    }

    [Fact]
    public async Task FalloPersistente_ReintentaTresVecesYQuedaFallida()
    {
        var repo = new NotificacionRepositoryFalso();
        var email = new EmailServiceFalso((false, "timeout"));
        var resultado = await Crear(repo, email).EnviarAsync(1, null, "CambioContrasena", "a@b.com", SinDatos);

        Assert.False(resultado);
        Assert.Equal(3, email.Enviados.Count);
        Assert.Equal("Fallida", repo.Estados.Single().Estado);
    }

    [Fact]
    public async Task FalloTemporal_SegundoIntentoExitoso()
    {
        var repo = new NotificacionRepositoryFalso();
        var email = new EmailServiceFalso((false, "timeout"), (true, null));
        Assert.True(await Crear(repo, email).EnviarAsync(1, null, "CambioContrasena", "a@b.com", SinDatos));
        Assert.Equal(2, email.Enviados.Count);
    }

    [Fact]
    public async Task SmtpNoConfigurado_NoReintenta()
    {
        var email = new EmailServiceFalso((false, "SMTP no configurado. Configure..."));
        await Crear(new NotificacionRepositoryFalso(), email).EnviarAsync(1, null, "CambioContrasena", "a@b.com", SinDatos);
        Assert.Single(email.Enviados);
    }

    [Fact]
    public async Task PlantillaConError_QuedaFallidaSinIntentarEnviar()
    {
        var repo = new NotificacionRepositoryFalso();
        var email = new EmailServiceFalso();
        var resultado = await Crear(repo, email, plantillas: new PlantillaFalsa(falla: true)).EnviarAsync(1, null, "X", "a@b.com", SinDatos);

        Assert.False(resultado);
        Assert.Empty(email.Enviados);
        Assert.Equal("Fallida", repo.Estados.Single().Estado);
    }

    [Fact]
    public async Task NotificacionDeCita_SeEnviaAlPaciente()
    {
        var citas = new CitaRepositoryFalso
        {
            Notificacion = new CitaNotificacionDto { CitaId = 5, UsuarioId = 9, Correo = "paciente@correo.com", NombrePaciente = "Ana", Servicio = "Consulta", Medico = "Dra. X", Clinica = "Sede", FechaHoraInicio = new DateTime(2027, 1, 4, 9, 0, 0) }
        };
        var email = new EmailServiceFalso((true, null));
        var plantillas = new PlantillaFalsa();

        var ok = await Crear(new NotificacionRepositoryFalso(), email, citas, plantillas).EnviarNotificacionCitaAsync(5, "CancelacionCita");

        Assert.True(ok);
        Assert.Equal("paciente@correo.com", email.Enviados.Single().Destino);
        Assert.Equal("09:00", plantillas.Construidas.Single().Datos["HORA"]);
    }

    [Fact]
    public async Task NotificacionDeCitaInexistente_DevuelveFalso()
    {
        var email = new EmailServiceFalso();
        Assert.False(await Crear(new NotificacionRepositoryFalso(), email).EnviarNotificacionCitaAsync(404, "CancelacionCita"));
        Assert.Empty(email.Enviados);
    }
}
