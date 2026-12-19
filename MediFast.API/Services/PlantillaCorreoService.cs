using System.Net;
using System.Text.RegularExpressions;
using MediFast.API.Interfaces;
using MediFast.API.Options;
using Microsoft.Extensions.Options;

namespace MediFast.API.Services;

// Arma los correos con las plantillas de Templates/Correos reemplazando los {{CAMPOS}}
public partial class PlantillaCorreoService(IOptions<CorreoOptions> opciones, IConfiguration configuration, IWebHostEnvironment entorno) : IPlantillaCorreoService
{
    private readonly CorreoOptions _opciones = opciones.Value;

    [GeneratedRegex(@"\{\{[A-Z0-9_]+\}\}")]
    private static partial Regex MarcadorRegex();

    public CorreoGenerado Construir(string tipo, IReadOnlyDictionary<string, string?> datos)
    {
        if (!_opciones.Tipos.TryGetValue(tipo, out var plantilla) || string.IsNullOrWhiteSpace(plantilla.Archivo))
            throw new InvalidOperationException($"No hay una plantilla de correo configurada para el tipo '{tipo}'.");

        // Valores que usan todas las plantillas
        var valores = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
        {
            ["URL_SITIO"] = configuration["AppUrls:WebBaseUrl"]?.TrimEnd('/') ?? "https://localhost:7191",
            ["ANIO"] = DateTime.Now.Year.ToString(),
            ["ASUNTO"] = plantilla.Asunto,
            ["TITULO"] = plantilla.Titulo,
            ["RESUMEN"] = plantilla.Resumen
        };
        foreach (var (clave, valor) in datos)
            valores[clave] = valor;

        var contenido = Reemplazar(LeerArchivo(plantilla.Archivo), valores);
        var layout = LeerArchivo(_opciones.Layout);
        // El contenido ya es HTML, no se vuelve a codificar
        var html = Reemplazar(layout.Replace("{{CONTENIDO}}", contenido), valores);

        return new CorreoGenerado(Reemplazar(plantilla.Asunto, valores, codificar: false), html);
    }

    private string LeerArchivo(string archivo)
    {
        var ruta = Path.Combine(AppContext.BaseDirectory, _opciones.RutaPlantillas, archivo);
        if (!File.Exists(ruta))
            ruta = Path.Combine(entorno.ContentRootPath, _opciones.RutaPlantillas, archivo);
        if (!File.Exists(ruta))
            throw new FileNotFoundException($"No se encontró la plantilla de correo '{archivo}'.", ruta);
        return File.ReadAllText(ruta);
    }

    private static string Reemplazar(string texto, IReadOnlyDictionary<string, string?> valores, bool codificar = true)
    {
        foreach (var (clave, valor) in valores)
        {
            var reemplazo = string.IsNullOrWhiteSpace(valor) ? "No indicado" : valor;
            texto = texto.Replace("{{" + clave.ToUpperInvariant() + "}}", codificar ? WebUtility.HtmlEncode(reemplazo) : reemplazo);
        }
        // Quita los campos que quedaron sin valor
        return MarcadorRegex().Replace(texto, string.Empty);
    }
}
