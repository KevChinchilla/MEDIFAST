using System.Text;
using MediFast.Web.Models;

namespace MediFast.Web.Helpers;

public static class CalendarioIcs
{
    public static string Generar(CitaDetalleViewModel cita, string urlSitio)
    {
        static string Fecha(DateTime d) => d.ToString("yyyyMMdd'T'HHmmss");
        static string Texto(string? t) => (t ?? string.Empty)
            .Replace("\\", "\\\\").Replace(";", "\\;").Replace(",", "\\,").Replace("\r", "").Replace("\n", "\\n");

        var sb = new StringBuilder();
        sb.Append("BEGIN:VCALENDAR\r\n");
        sb.Append("VERSION:2.0\r\n");
        sb.Append("PRODID:-//MediFast//Citas//ES\r\n");
        sb.Append("CALSCALE:GREGORIAN\r\n");
        sb.Append("METHOD:PUBLISH\r\n");
        // Costa Rica es UTC-6 todo el año
        sb.Append("BEGIN:VTIMEZONE\r\nTZID:America/Costa_Rica\r\nBEGIN:STANDARD\r\nDTSTART:19700101T000000\r\nTZOFFSETFROM:-0600\r\nTZOFFSETTO:-0600\r\nTZNAME:CST\r\nEND:STANDARD\r\nEND:VTIMEZONE\r\n");
        sb.Append("BEGIN:VEVENT\r\n");
        sb.Append($"UID:cita-{cita.CitaId}@medifast\r\n");
        sb.Append($"DTSTAMP:{DateTime.UtcNow:yyyyMMdd'T'HHmmss'Z'}\r\n");
        sb.Append($"DTSTART;TZID=America/Costa_Rica:{Fecha(cita.FechaHoraInicio)}\r\n");
        sb.Append($"DTEND;TZID=America/Costa_Rica:{Fecha(cita.FechaHoraFin)}\r\n");
        sb.Append($"SUMMARY:{Texto($"Cita MediFast: {cita.Servicio}")}\r\n");
        sb.Append($"LOCATION:{Texto($"{cita.Clinica}, {cita.DireccionClinica}")}\r\n");
        sb.Append($"DESCRIPTION:{Texto($"Médico: {cita.Medico}\nTeléfono de la clínica: {cita.TelefonoClinica}\nGestione su cita en {urlSitio}/Citas/Detalle/{cita.CitaId}")}\r\n");
        sb.Append("BEGIN:VALARM\r\nTRIGGER:-PT2H\r\nACTION:DISPLAY\r\nDESCRIPTION:Recordatorio de su cita MediFast\r\nEND:VALARM\r\n");
        sb.Append("END:VEVENT\r\n");
        sb.Append("END:VCALENDAR\r\n");
        return sb.ToString();
    }
}
