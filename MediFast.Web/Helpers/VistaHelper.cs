using System.Globalization;
using System.Text.Json;

namespace MediFast.Web.Helpers;

public static class VistaHelper
{
    private static readonly JsonSerializerOptions JsonCamel = new(JsonSerializerDefaults.Web);
    public static readonly CultureInfo CulturaCr = new("es-CR");

    // Para pasar un registro a un atributo data-* (para el modal de editar)
    public static string Json(object valor) => JsonSerializer.Serialize(valor, JsonCamel);

    // Color del estado de la cita
    public static string ClaseEstado(string estado) => estado switch
    {
        "Agendada" => "text-bg-primary",
        "Reprogramada" => "text-bg-warning",
        "Cancelada" => "text-bg-secondary",
        "Atendida" => "text-bg-success",
        "No asistió" => "text-bg-danger",
        _ => "text-bg-light"
    };

    // Ícono para no depender solo del color
    public static string IconoEstado(string estado) => estado switch
    {
        "Agendada" => "●",
        "Reprogramada" => "↻",
        "Cancelada" => "✕",
        "Atendida" => "✓",
        "No asistió" => "!",
        _ => "•"
    };

    public static string Moneda(decimal? valor) => valor.HasValue ? "₡" + valor.Value.ToString("N2", CulturaCr) : "Consultar";

    public static string FechaLarga(DateTime fecha)
    {
        var texto = fecha.ToString("dddd d 'de' MMMM 'de' yyyy", CulturaCr);
        return char.ToUpper(texto[0], CulturaCr) + texto[1..];
    }
}
