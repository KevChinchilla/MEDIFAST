using MediFast.API.Controllers;
using MediFast.API.Interfaces;
using MediFast.API.Options;
using MediFast.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace MediFast.Tests;

public class RecordatorioYErroresTests
{
    private static (RecordatorioCitasService Servicio, NotificacionServiceFalso Notificaciones) CrearRecordatorios(CitaRepositoryFalso citas)
    {
        var notificaciones = new NotificacionServiceFalso();
        var proveedor = new ServiceCollection()
            .AddSingleton<ICitaRepository>(citas)
            .AddSingleton<INotificacionService>(notificaciones)
            .BuildServiceProvider();
        var servicio = new RecordatorioCitasService(proveedor.GetRequiredService<IServiceScopeFactory>(),
            Microsoft.Extensions.Options.Options.Create(new RecordatorioOptions()), NullLogger<RecordatorioCitasService>.Instance);
        return (servicio, notificaciones);
    }

    [Fact]
    public async Task Recordatorios_EnviaUnoPorCadaCitaPendiente()
    {
        var (servicio, notificaciones) = CrearRecordatorios(new CitaRepositoryFalso { ParaRecordatorio = [10, 11, 12] });
        Assert.Equal(3, await servicio.EnviarPendientesAsync(24));
        Assert.All(notificaciones.DeCita, n => Assert.Equal(TiposNotificacion.RecordatorioCita, n.Tipo));
    }

    [Fact]
    public async Task Recordatorios_FalloDeBaseDeDatos_NoDetieneLaApi()
    {
        var (servicio, _) = CrearRecordatorios(new CitaRepositoryFalso { FallaRecordatorio = true });
        Assert.Equal(0, await servicio.EnviarPendientesAsync(24));
    }

    private static (ErroresController Controlador, ErrorLogRepositoryFalso Repo) CrearErrores(string? claveRecibida)
    {
        var repo = new ErrorLogRepositoryFalso();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["RegistroErrores:ClaveWeb"] = "clave-correcta" }).Build();
        var contexto = new DefaultHttpContext();
        if (claveRecibida is not null) contexto.Request.Headers[ErroresController.EncabezadoClave] = claveRecibida;
        return (new ErroresController(repo, config) { ControllerContext = new ControllerContext { HttpContext = contexto } }, repo);
    }

    private static readonly ErrorWebRequest Error = new() { CorrelacionId = Guid.NewGuid(), TipoExcepcion = "System.Exception", Mensaje = "Falla" };

    [Fact]
    public async Task ErrorWeb_SinClave_Rechaza()
    {
        var (controlador, repo) = CrearErrores(null);
        Assert.IsType<UnauthorizedResult>(await controlador.RegistrarErrorWeb(Error));
        Assert.Empty(repo.Registros);
    }

    [Fact]
    public async Task ErrorWeb_ClaveIncorrecta_Rechaza()
    {
        var (controlador, repo) = CrearErrores("otra");
        Assert.IsType<UnauthorizedResult>(await controlador.RegistrarErrorWeb(Error));
        Assert.Empty(repo.Registros);
    }

    [Fact]
    public async Task ErrorWeb_ClaveCorrecta_SeRegistraComoWeb()
    {
        var (controlador, repo) = CrearErrores("clave-correcta");
        Assert.IsType<NoContentResult>(await controlador.RegistrarErrorWeb(Error));
        Assert.Equal("WEB", repo.Registros.Single());
    }
}
