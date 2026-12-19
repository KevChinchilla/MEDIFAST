using MediFast.API.DTOs;
using MediFast.API.Interfaces;

namespace MediFast.API.Services;

public class MedicoAgendaService(IMedicoRepository medicos) : IMedicoAgendaService
{
    public async Task<SemanaAgendaDto> ObtenerSemanaAsync(int usuarioId, DateTime? desde)
    {
        var lunes = Lunes(desde ?? DateTime.Today);
        var domingo = lunes.AddDays(6);
        var franjas = await medicos.ListarHorarioAsync(usuarioId);
        var citas = await medicos.ListarAgendaAsync(usuarioId, lunes, domingo, null);
        var bloqueos = await medicos.ListarBloqueosAsync(usuarioId, lunes, domingo);
        return ArmarSemana(lunes, franjas, citas, bloqueos, DateTime.Now);
    }

    public static DateTime Lunes(DateTime fecha) => fecha.Date.AddDays(-(((int)fecha.DayOfWeek + 6) % 7));

    // Recorre cada franja del día y la parte en tramos libres, citas y bloqueos
    public static SemanaAgendaDto ArmarSemana(DateTime lunes, IEnumerable<FranjaMedicoDto> franjas,
        IEnumerable<AgendaCitaDto> citas, IEnumerable<BloqueoDto> bloqueos, DateTime ahora)
    {
        var listaFranjas = franjas.ToList();
        // Las canceladas no ocupan espacio
        var listaCitas = citas.Where(c => c.EstadoCitaId != 3).ToList();
        var listaBloqueos = bloqueos.ToList();
        var semana = new SemanaAgendaDto { Desde = lunes, Hasta = lunes.AddDays(6) };

        for (var i = 0; i < 7; i++)
        {
            var fecha = lunes.AddDays(i);
            var diaSemana = i + 1;
            var dia = new DiaAgendaDto { Fecha = fecha };

            foreach (var franja in listaFranjas.Where(f => f.DiaSemana == diaSemana).OrderBy(f => f.HoraInicio))
            {
                dia.Clinica ??= franja.Clinica;
                var inicio = fecha + franja.HoraInicio;
                var fin = fecha + franja.HoraFin;

                var ocupados = listaCitas
                    .Where(c => c.FechaHoraInicio < fin && c.FechaHoraFin > inicio)
                    .Select(c => new TramoAgendaDto
                    {
                        Inicio = c.FechaHoraInicio, Fin = c.FechaHoraFin, Tipo = "Cita", CitaId = c.CitaId,
                        Titulo = c.Paciente, Detalle = $"{c.Servicio} · {c.Estado}"
                    })
                    .Concat(listaBloqueos
                        .Where(b => b.FechaHoraInicio < fin && b.FechaHoraFin > inicio)
                        .Select(b => new TramoAgendaDto
                        {
                            Inicio = b.FechaHoraInicio, Fin = b.FechaHoraFin, Tipo = "Bloqueo", BloqueoId = b.BloqueoId,
                            Titulo = "Bloqueado", Detalle = b.Motivo
                        }))
                    .OrderBy(t => t.Inicio)
                    .ToList();

                var cursor = inicio;
                foreach (var t in ocupados)
                {
                    var tIni = t.Inicio < cursor ? cursor : t.Inicio;
                    var tFin = t.Fin > fin ? fin : t.Fin;
                    if (tFin <= tIni) continue;
                    if (tIni > cursor) AgregarLibre(dia, cursor, tIni, ahora);
                    t.Inicio = tIni;
                    t.Fin = tFin;
                    dia.Tramos.Add(t);
                    cursor = tFin;
                }
                if (cursor < fin) AgregarLibre(dia, cursor, fin, ahora);
            }

            semana.Dias.Add(dia);
        }
        return semana;
    }

    // Lo libre que ya pasó se muestra aparte y no cuenta como disponible
    private static void AgregarLibre(DiaAgendaDto dia, DateTime inicio, DateTime fin, DateTime ahora)
    {
        if (fin <= ahora)
        {
            dia.Tramos.Add(new TramoAgendaDto { Inicio = inicio, Fin = fin, Tipo = "Pasado", Titulo = "Ya pasó" });
            return;
        }
        if (inicio < ahora)
        {
            dia.Tramos.Add(new TramoAgendaDto { Inicio = inicio, Fin = ahora, Tipo = "Pasado", Titulo = "Ya pasó" });
            inicio = ahora;
        }
        dia.Tramos.Add(new TramoAgendaDto { Inicio = inicio, Fin = fin, Tipo = "Libre", Titulo = "Disponible" });
        dia.MinutosLibres += (int)(fin - inicio).TotalMinutes;
    }
}
