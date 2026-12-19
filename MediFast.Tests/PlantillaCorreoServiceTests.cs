using MediFast.API.Options;
using MediFast.API.Services;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace MediFast.Tests;

public class PlantillaCorreoServiceTests
{
    private static readonly string CarpetaApi = BuscarCarpetaApi();
    private static readonly IConfiguration Configuracion = new ConfigurationBuilder()
        .SetBasePath(CarpetaApi).AddJsonFile("appsettings.json").Build();

    private static string BuscarCarpetaApi()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "MediFast.API", "appsettings.json")))
            dir = dir.Parent;
        return dir is null ? throw new DirectoryNotFoundException("No se encontró la carpeta MediFast.API.") : Path.Combine(dir.FullName, "MediFast.API");
    }

    private static PlantillaCorreoService CrearServicio()
    {
        var opciones = new CorreoOptions();
        Configuracion.GetSection(CorreoOptions.Seccion).Bind(opciones);
        return new PlantillaCorreoService(Microsoft.Extensions.Options.Options.Create(opciones), Configuracion, new EntornoFalso(CarpetaApi));
    }

    private static readonly Dictionary<string, string?> Datos = new()
    {
        ["NOMBRE"] = "Ana <b>", ["SERVICIO"] = "Consulta", ["MEDICO"] = "Dra. Vargas", ["CLINICA"] = "MediFast San José",
        ["DIRECCION"] = "San Pedro", ["TELEFONO_CLINICA"] = "2200-1000", ["FECHA"] = "lunes 4 de enero", ["HORA"] = "09:00",
        ["FECHA_ANTERIOR"] = "01/01/2027 08:00", ["OBSERVACION"] = "", ["ENLACE"] = "https://localhost:7191/Cuenta/Restablecer?token=a&b", ["MINUTOS"] = "30"
    };

    [Theory]
    [InlineData("ConfirmacionCita")]
    [InlineData("ReprogramacionCita")]
    [InlineData("CancelacionCita")]
    [InlineData("RecordatorioCita")]
    [InlineData("RecuperacionContrasena")]
    [InlineData("CambioContrasena")]
    public void Construir_NoDejaMarcadoresYCodificaValores(string tipo)
    {
        var correo = CrearServicio().Construir(tipo, Datos);

        Assert.DoesNotContain("{{", correo.Html);
        Assert.DoesNotContain("<b>", correo.Html);
        Assert.Contains("Ana &lt;b&gt;", correo.Html);
        Assert.StartsWith("MediFast - ", correo.Asunto);
    }

    [Fact]
    public void Construir_ValorVacio_MuestraNoIndicado()
    {
        var correo = CrearServicio().Construir("CancelacionCita", Datos);
        Assert.Contains("No indicado", correo.Html);
    }

    [Fact]
    public void Construir_TipoSinPlantilla_LanzaExcepcion()
    {
        Assert.Throws<InvalidOperationException>(() => CrearServicio().Construir("TipoInexistente", Datos));
    }
}
