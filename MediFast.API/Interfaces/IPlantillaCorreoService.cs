namespace MediFast.API.Interfaces;

public interface IPlantillaCorreoService
{
    CorreoGenerado Construir(string tipo, IReadOnlyDictionary<string, string?> datos);
}

public record CorreoGenerado(string Asunto, string Html);
