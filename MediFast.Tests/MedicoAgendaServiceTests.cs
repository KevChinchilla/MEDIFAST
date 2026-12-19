using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using MediFast.API.Services;
using Xunit;

namespace MediFast.Tests;

// Cómo se arma la semana del médico a partir de franjas, citas y bloqueos
public class MedicoAgendaServiceTests
{
    private static readonly DateTime Lunes = new(2027, 1, 4);
    private static readonly DateTime Antes = new(2027, 1, 1, 7, 0, 0);

    private static FranjaMedicoDto Franja(byte dia, int desde = 8, int hasta = 16, string clinica = "MediFast San José") =>
        new() { DiaSemana = dia, HoraInicio = TimeSpan.FromHours(desde), HoraFin = TimeSpan.FromHours(hasta), Clinica = clinica };

    private static AgendaCitaDto Cita(int id, DateTime inicio, int minutos = 30, byte estado = 1) =>
        new() { CitaId = id, FechaHoraInicio = inicio, FechaHoraFin = inicio.AddMinutes(minutos), EstadoCitaId = estado, Estado = "Agendada", Paciente = "Ana", Servicio = "Consulta" };

    [Fact]
    public void Lunes_DevuelveElLunesDeLaSemana()
    {
        Assert.Equal(Lunes, MedicoAgendaService.Lunes(new DateTime(2027, 1, 7)));
        Assert.Equal(Lunes, MedicoAgendaService.Lunes(new DateTime(2027, 1, 10)));
        Assert.Equal(Lunes, MedicoAgendaService.Lunes(Lunes));
    }

    [Fact]
    public void DiaSinCitas_EsTodoLibre()
    {
        var semana = MedicoAgendaService.ArmarSemana(Lunes, [Franja(1)], [], [], Antes);

        var lunes = semana.Dias[0];
        Assert.Equal(7, semana.Dias.Count);
        Assert.Single(lunes.Tramos);
        Assert.Equal("Libre", lunes.Tramos[0].Tipo);
        Assert.Equal(480, lunes.MinutosLibres);
        Assert.Equal("MediFast San José", lunes.Clinica);
        Assert.Empty(semana.Dias[1].Tramos);
    }

    [Fact]
    public void CitaEnMedio_ParteLaFranjaEnTresTramos()
    {
        var semana = MedicoAgendaService.ArmarSemana(Lunes, [Franja(1)], [Cita(9, Lunes.AddHours(10))], [], Antes);

        var tipos = string.Join(",", semana.Dias[0].Tramos.Select(t => t.Tipo));
        Assert.Equal("Libre,Cita,Libre", tipos);
        Assert.Equal(9, semana.Dias[0].Tramos[1].CitaId);
        Assert.Equal(450, semana.Dias[0].MinutosLibres);
    }

    [Fact]
    public void CitaCancelada_NoOcupaEspacio()
    {
        var semana = MedicoAgendaService.ArmarSemana(Lunes, [Franja(1)], [Cita(9, Lunes.AddHours(10), estado: 3)], [], Antes);

        Assert.Single(semana.Dias[0].Tramos);
        Assert.Equal(480, semana.Dias[0].MinutosLibres);
    }

    [Fact]
    public void BloqueoDeVariosDias_SeRecortaAlHorarioDeCadaDia()
    {
        var bloqueo = new BloqueoDto { BloqueoId = 3, FechaHoraInicio = Lunes.AddHours(12), FechaHoraFin = Lunes.AddDays(1).AddHours(10), Motivo = "Congreso" };
        var semana = MedicoAgendaService.ArmarSemana(Lunes, [Franja(1), Franja(2)], [], [bloqueo], Antes);

        var lunes = semana.Dias[0].Tramos;
        Assert.Equal("Libre", lunes[0].Tipo);
        Assert.Equal("Bloqueo", lunes[1].Tipo);
        Assert.Equal(Lunes.AddHours(16), lunes[1].Fin);
        var martes = semana.Dias[1].Tramos;
        Assert.Equal("Bloqueo", martes[0].Tipo);
        Assert.Equal(Lunes.AddDays(1).AddHours(8), martes[0].Inicio);
        Assert.Equal(360, semana.Dias[1].MinutosLibres);
    }

    [Fact]
    public void LoLibreQueYaPaso_NoCuentaComoDisponible()
    {
        var ahora = Lunes.AddHours(12);
        var semana = MedicoAgendaService.ArmarSemana(Lunes, [Franja(1)], [], [], ahora);

        var tramos = semana.Dias[0].Tramos;
        Assert.Equal("Pasado", tramos[0].Tipo);
        Assert.Equal(ahora, tramos[1].Inicio);
        Assert.Equal(240, semana.Dias[0].MinutosLibres);
    }

    [Fact]
    public async Task ObtenerSemana_ConsultaDeLunesADomingo()
    {
        var repo = new MedicoRepositoryFalso();
        var semana = await new MedicoAgendaService(repo).ObtenerSemanaAsync(5, new DateTime(2027, 1, 6));

        Assert.Equal(Lunes, repo.Desde);
        Assert.Equal(Lunes.AddDays(6), repo.Hasta);
        Assert.Equal(Lunes, semana.Desde);
    }
}

public class MedicoRepositoryFalso : IMedicoRepository
{
    public DateTime? Desde { get; private set; }
    public DateTime? Hasta { get; private set; }

    public Task<MedicoCuentaDto?> ObtenerPorUsuarioAsync(int usuarioId) => Task.FromResult<MedicoCuentaDto?>(new MedicoCuentaDto());
    public Task<MedicoResumenDto> ObtenerResumenAsync(int usuarioId) => Task.FromResult(new MedicoResumenDto());
    public Task<IEnumerable<AgendaCitaDto>> ListarAgendaAsync(int usuarioId, DateTime desde, DateTime hasta, byte? estadoCitaId)
    {
        Desde = desde; Hasta = hasta;
        return Task.FromResult(Enumerable.Empty<AgendaCitaDto>());
    }
    public Task<IEnumerable<FranjaMedicoDto>> ListarHorarioAsync(int usuarioId) => Task.FromResult(Enumerable.Empty<FranjaMedicoDto>());
    public Task<IEnumerable<BloqueoDto>> ListarBloqueosAsync(int usuarioId, DateTime? desde, DateTime? hasta) => Task.FromResult(Enumerable.Empty<BloqueoDto>());
    public Task<int> CrearBloqueoAsync(int usuarioId, CrearBloqueoRequest request) => Task.FromResult(1);
    public Task EliminarBloqueoAsync(int usuarioId, int bloqueoId) => Task.CompletedTask;
    public Task RegistrarAsistenciaAsync(int usuarioId, int citaId, byte estadoCitaId, string? observacion) => Task.CompletedTask;
}
