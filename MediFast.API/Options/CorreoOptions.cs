namespace MediFast.API.Options;

// Sección "Correos" del appsettings.json
public class CorreoOptions
{
    public const string Seccion = "Correos";

    public string RutaPlantillas { get; set; } = Path.Combine("Templates", "Correos");

    public string Layout { get; set; } = "_Layout.html";

    public Dictionary<string, PlantillaCorreoOptions> Tipos { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public class PlantillaCorreoOptions
{
    public string Asunto { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Archivo { get; set; } = string.Empty;
    public string Resumen { get; set; } = string.Empty;
}
