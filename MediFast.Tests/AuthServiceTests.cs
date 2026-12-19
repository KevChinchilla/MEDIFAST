using MediFast.API.DTOs;
using MediFast.API.Models;
using MediFast.API.Services;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace MediFast.Tests;

public class AuthServiceTests
{
    private static AuthService Crear(UsuarioRepositoryFalso usuarios, NotificacionServiceFalso? notificaciones = null) =>
        new(usuarios, new JwtServiceFalso(), notificaciones ?? new NotificacionServiceFalso(), new ConfigurationBuilder().Build());

    private static RegistroUsuarioRequest Registro(string tipo, string identificacion, DateTime? nacimiento = null) => new()
    {
        Nombre = "Ana", Apellidos = "Prueba", Correo = "ana@correo.com", TipoIdentificacion = tipo,
        Identificacion = identificacion, FechaNacimiento = nacimiento, Contrasena = "Clave1234", ConfirmarContrasena = "Clave1234"
    };

    [Theory]
    [InlineData("Nacional", "12345678")]
    [InlineData("Nacional", "1234567890")]
    [InlineData("DIMEX", "1234567890")]
    [InlineData("Pasaporte", "AB12")]
    [InlineData("Otro", "123456789")]
    public async Task Registrar_IdentificacionInvalida_Rechaza(string tipo, string identificacion)
    {
        var usuarios = new UsuarioRepositoryFalso();
        await Assert.ThrowsAsync<ArgumentException>(() => Crear(usuarios).RegistrarAsync(Registro(tipo, identificacion)));
        Assert.False(usuarios.Registrado);
    }

    [Fact]
    public async Task Registrar_FechaNacimientoFutura_Rechaza()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            Crear(new UsuarioRepositoryFalso()).RegistrarAsync(Registro("Nacional", "101110111", DateTime.Today.AddDays(1))));
    }

    [Fact]
    public async Task Login_CorreoNoRegistrado_DevuelveNulo()
    {
        Assert.Null(await Crear(new UsuarioRepositoryFalso()).LoginAsync(new LoginRequest { Correo = "x@y.com", Contrasena = "Clave1234" }));
    }

    [Fact]
    public async Task Login_CuentaBloqueada_LanzaCuentaBloqueada()
    {
        var usuarios = new UsuarioRepositoryFalso { Usuario = new UsuarioAuthRecord { UsuarioId = 1, Activo = true, BloqueadoHasta = DateTime.Now.AddMinutes(10) } };
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => Crear(usuarios).LoginAsync(new LoginRequest { Correo = "a@b.com", Contrasena = "x" }));
        Assert.Equal("CUENTA_BLOQUEADA", ex.Message);
    }

    [Fact]
    public async Task Recuperacion_CorreoInexistente_NoEnviaNadaNiRevelaInformacion()
    {
        var usuarios = new UsuarioRepositoryFalso();
        var notificaciones = new NotificacionServiceFalso();
        await Crear(usuarios, notificaciones).SolicitarRecuperacionAsync(new RecuperacionRequest { Correo = "nadie@correo.com" }, "127.0.0.1");
        Assert.False(usuarios.RecuperacionCreada);
        Assert.Empty(notificaciones.Directas);
    }

    [Fact]
    public async Task Recuperacion_CorreoRegistrado_EnviaPlantillaConEnlace()
    {
        var usuarios = new UsuarioRepositoryFalso { Usuario = new UsuarioAuthRecord { UsuarioId = 3, Activo = true, Nombre = "Ana", Correo = "ana@correo.com" } };
        var notificaciones = new NotificacionServiceFalso();
        await Crear(usuarios, notificaciones).SolicitarRecuperacionAsync(new RecuperacionRequest { Correo = "ana@correo.com" }, null);

        var envio = notificaciones.Directas.Single();
        Assert.True(usuarios.RecuperacionCreada);
        Assert.Equal(TiposNotificacion.RecuperacionContrasena, envio.Tipo);
        Assert.Contains("/Cuenta/Restablecer?token=", envio.Datos["ENLACE"]);
        Assert.Equal("30", envio.Datos["MINUTOS"]);
    }
}
