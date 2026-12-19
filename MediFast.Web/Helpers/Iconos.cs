using Microsoft.AspNetCore.Html;

namespace MediFast.Web.Helpers;

// Íconos SVG de línea que se dibujan solos (la animación está en site.css, clase mf-trazo)
public static class Iconos
{
    private static HtmlString Svg(string clase, string viewBox, string trazos) =>
        new($"<svg class=\"mf-trazo {clase}\" viewBox=\"{viewBox}\" aria-hidden=\"true\" focusable=\"false\">{trazos}</svg>");

    // Línea de latido. Con "bucle" se repite siempre
    public static HtmlString Latido(string clase = "") =>
        Svg(clase, "0 0 300 48", "<path pathLength=\"1\" d=\"M0 26 H96 L106 26 L114 8 L124 44 L134 4 L144 26 H300\" />");

    public static HtmlString Check(string clase = "") =>
        Svg(clase, "0 0 24 24", "<circle pathLength=\"1\" cx=\"12\" cy=\"12\" r=\"10\" /><path pathLength=\"1\" class=\"mf-trazo-2\" d=\"M7.5 12.5l3 3 6-6.5\" />");

    public static HtmlString Alerta(string clase = "") =>
        Svg(clase, "0 0 24 24", "<circle pathLength=\"1\" cx=\"12\" cy=\"12\" r=\"10\" /><path pathLength=\"1\" class=\"mf-trazo-2\" d=\"M12 7v6M12 16.5v.5\" />");

    public static HtmlString Error(string clase = "") =>
        Svg(clase, "0 0 24 24", "<circle pathLength=\"1\" cx=\"12\" cy=\"12\" r=\"10\" /><path pathLength=\"1\" class=\"mf-trazo-2\" d=\"M8.5 8.5l7 7M15.5 8.5l-7 7\" />");

    public static HtmlString Calendario(string clase = "") =>
        Svg(clase, "0 0 48 48", "<rect pathLength=\"1\" x=\"7\" y=\"10\" width=\"34\" height=\"31\" rx=\"5\" /><path pathLength=\"1\" class=\"mf-trazo-2\" d=\"M7 19h34M16 6v8M32 6v8\" /><path pathLength=\"1\" class=\"mf-trazo-3\" d=\"M19 29.5l4 4 7-8\" />");

    public static HtmlString Lupa(string clase = "") =>
        Svg(clase, "0 0 24 24", "<circle pathLength=\"1\" cx=\"10.5\" cy=\"10.5\" r=\"6.5\" /><path pathLength=\"1\" class=\"mf-trazo-2\" d=\"M15.5 15.5L20 20\" />");

    // Corazón con una línea de latido adentro
    public static HtmlString Corazon(string clase = "") =>
        Svg(clase, "0 0 48 48", "<path pathLength=\"1\" d=\"M24 41s-15-9.2-15-20.2C9 15 13 11 18 11c3 0 5 1.6 6 3.6C25 12.6 27 11 30 11c5 0 9 4 9 9.8C39 31.8 24 41 24 41z\" /><path pathLength=\"1\" class=\"mf-trazo-2\" d=\"M12 24h7l2-4 3 8 2.5-6 1.5 2h8\" />");
}
