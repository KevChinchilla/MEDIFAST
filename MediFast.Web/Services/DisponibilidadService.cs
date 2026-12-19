using System.Globalization;
using MediFast.Web.Models;

namespace MediFast.Web.Services;

// Pide los horarios libres al API y los agrupa por día. Lo usan el paciente y el admin
public static class DisponibilidadService
{
    private static readonly CultureInfo CulturaCr = new("es-CR");

    public static async Task<(int Codigo, object Cuerpo)> ConsultarAsync(
        IMediFastApiClient api, int medicoId, int clinicaId, int servicioId, DateTime? desde, int dias)
    {
        if (medicoId <= 0 || clinicaId <= 0 || servicioId <= 0)
            return (400, new { mensaje = "Seleccione servicio, clínica y médico para consultar horarios." });

        var hoy = DateTime.Today;
        var limite = hoy.AddDays(90);
        var inicio = (desde ?? hoy).Date;
        if (inicio < hoy) inicio = hoy;
        if (inicio > limite) inicio = limite;
        var fin = inicio.AddDays(dias - 1);
        if (fin > limite) fin = limite;

        var url = $"api/disponibilidad?medicoId={medicoId}&clinicaId={clinicaId}&servicioId={servicioId}&desde={inicio:yyyy-MM-dd}&hasta={fin:yyyy-MM-dd}";
        var resultado = await api.GetAsync<List<HorarioDisponibleViewModel>>(url);
        if (!resultado.Success)
            return (resultado.StatusCode == 401 ? 401 : resultado.StatusCode == 400 ? 400 : 502, new { mensaje = resultado.Message });

        var porDia = (resultado.Data ?? [])
            .GroupBy(x => x.FechaHoraInicio.Date)
            .OrderBy(g => g.Key)
            .Select(g => new
            {
                fecha = g.Key.ToString("yyyy-MM-dd"),
                titulo = Capitalizar(g.Key.ToString("dddd d 'de' MMMM", CulturaCr)),
                horarios = g.OrderBy(x => x.FechaHoraInicio).Select(x => new
                {
                    valor = x.FechaHoraInicio.ToString("yyyy-MM-ddTHH:mm"),
                    texto = x.FechaHoraInicio.ToString("HH:mm"),
                    fin = x.FechaHoraFin.ToString("HH:mm")
                })
            });

        return (200, new
        {
            desde = inicio.ToString("yyyy-MM-dd"),
            hasta = fin.ToString("yyyy-MM-dd"),
            rango = $"{inicio.ToString("d MMM", CulturaCr)} – {fin.ToString("d MMM yyyy", CulturaCr)}",
            anterior = inicio > hoy ? inicio.AddDays(-dias).ToString("yyyy-MM-dd") : null,
            siguiente = fin < limite ? fin.AddDays(1).ToString("yyyy-MM-dd") : null,
            total = resultado.Data?.Count ?? 0,
            dias = porDia
        });
    }

    private static string Capitalizar(string texto) => string.IsNullOrEmpty(texto) ? texto : char.ToUpper(texto[0], CulturaCr) + texto[1..];
}
