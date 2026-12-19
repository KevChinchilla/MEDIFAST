using MediFast.API.DTOs;
using MediFast.API.Interfaces;
using MediFast.API.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;

namespace MediFast.Tests;

// Clases falsas para probar los servicios sin BD ni correo
public class NotificacionRepositoryFalso : INotificacionRepository
{
    public List<(long Id, string Tipo, string Correo, string Asunto)> Registradas { get; } = [];
    public List<(long Id, string Estado, string? Error)> Estados { get; } = [];
    public Task<long> RegistrarAsync(int usuarioId, int? citaId, string tipo, string correo, string asunto)
    {
        var id = Registradas.Count + 1L;
        Registradas.Add((id, tipo, correo, asunto));
        return Task.FromResult(id);
    }
    public Task ActualizarEstadoAsync(long notificacionId, string estado, string? detalleError)
    {
        Estados.Add((notificacionId, estado, detalleError));
        return Task.CompletedTask;
    }
}

public class EmailServiceFalso(params (bool, string?)[] respuestas) : IEmailService
{
    private int _llamada;
    public List<(string Destino, string Asunto, string Html)> Enviados { get; } = [];
    public Task<(bool Enviado, string? Error)> EnviarAsync(string destino, string asunto, string html)
    {
        Enviados.Add((destino, asunto, html));
        var r = respuestas.Length == 0 ? (true, null) : respuestas[Math.Min(_llamada, respuestas.Length - 1)];
        _llamada++;
        return Task.FromResult(r);
    }
}

public class PlantillaFalsa(bool falla = false) : IPlantillaCorreoService
{
    public List<(string Tipo, IReadOnlyDictionary<string, string?> Datos)> Construidas { get; } = [];
    public CorreoGenerado Construir(string tipo, IReadOnlyDictionary<string, string?> datos)
    {
        if (falla) throw new InvalidOperationException("Plantilla no configurada");
        Construidas.Add((tipo, datos));
        return new CorreoGenerado($"Asunto {tipo}", $"<p>{tipo}</p>");
    }
}

public class NotificacionServiceFalso : INotificacionService
{
    public bool Resultado { get; set; } = true;
    public List<(int CitaId, string Tipo, IReadOnlyDictionary<string, string?>? Datos)> DeCita { get; } = [];
    public List<(int UsuarioId, string Tipo, string Correo, IReadOnlyDictionary<string, string?> Datos)> Directas { get; } = [];
    public Task<bool> EnviarAsync(int usuarioId, int? citaId, string tipo, string correo, IReadOnlyDictionary<string, string?> datos)
    {
        Directas.Add((usuarioId, tipo, correo, datos));
        return Task.FromResult(Resultado);
    }
    public Task<bool> EnviarNotificacionCitaAsync(int citaId, string tipo, IReadOnlyDictionary<string, string?>? datosAdicionales = null)
    {
        DeCita.Add((citaId, tipo, datosAdicionales));
        return Task.FromResult(Resultado);
    }
}

public class CitaRepositoryFalso : ICitaRepository
{
    public CitaNotificacionDto? Notificacion { get; set; }
    public CitaDetalleCompletoDto? Detalle { get; set; }
    public List<int> ParaRecordatorio { get; set; } = [];
    public bool FallaRecordatorio { get; set; }
    public CrearCitaRequest? UltimaAgendada { get; private set; }
    public string? UltimaObservacion { get; private set; }
    public Task<int> AgendarAsync(int pacienteId, int usuarioId, CrearCitaRequest request) { UltimaAgendada = request; return Task.FromResult(77); }
    public Task<IEnumerable<CitaDto>> ListarPorPacienteAsync(int pacienteId) => Task.FromResult(Enumerable.Empty<CitaDto>());
    public Task<CitaDetalleCompletoDto?> ObtenerDetalleAsync(int citaId, int? pacienteId, bool esAdministrador) => Task.FromResult(Detalle);
    public Task<IEnumerable<HistorialCitaDto>> ObtenerHistorialAsync(int citaId, int? pacienteId, bool esAdministrador) => Task.FromResult(Enumerable.Empty<HistorialCitaDto>());
    public Task<CitaNotificacionDto?> ObtenerDatosNotificacionAsync(int citaId) => Task.FromResult(Notificacion);
    public Task ReprogramarAsync(int citaId, int? pacienteId, int usuarioId, DateTime nuevaFecha, bool esAdministrador) => Task.CompletedTask;
    public Task CancelarAsync(int citaId, int? pacienteId, int usuarioId, string? observacion, bool esAdministrador) { UltimaObservacion = observacion; return Task.CompletedTask; }
    public Task<IEnumerable<int>> ListarParaRecordatorioAsync(int horasAntes) =>
        FallaRecordatorio ? throw new InvalidOperationException("Sin conexión") : Task.FromResult<IEnumerable<int>>(ParaRecordatorio);
}

public class UsuarioRepositoryFalso : IUsuarioRepository
{
    public UsuarioAuthRecord? Usuario { get; set; }
    public bool Registrado { get; private set; }
    public bool RecuperacionCreada { get; private set; }
    public Task<int> RegistrarAsync(RegistroUsuarioRequest request, string hash) { Registrado = true; return Task.FromResult(1); }
    public Task<UsuarioAuthRecord?> ObtenerPorCorreoAsync(string correo) => Task.FromResult(Usuario);
    public Task RegistrarIntentoAsync(int usuarioId, bool exito) => Task.CompletedTask;
    public Task<string?> ObtenerHashAsync(int usuarioId) => Task.FromResult<string?>(null);
    public Task CambiarContrasenaAsync(int usuarioId, string hash) => Task.CompletedTask;
    public Task<PerfilUsuarioDto?> ObtenerPerfilAsync(int usuarioId) => Task.FromResult<PerfilUsuarioDto?>(null);
    public Task ActualizarPerfilAsync(int usuarioId, ActualizarPerfilRequest request) => Task.CompletedTask;
    public Task CrearRecuperacionAsync(int usuarioId, byte[] tokenHash, DateTime expiracion, string? ip) { RecuperacionCreada = true; return Task.CompletedTask; }
    public Task<RecuperacionRecord?> ObtenerRecuperacionAsync(byte[] tokenHash) => Task.FromResult<RecuperacionRecord?>(null);
    public Task ConsumirRecuperacionAsync(byte[] tokenHash, string nuevoHash) => Task.CompletedTask;
}

public class JwtServiceFalso : IJwtService
{
    public (string Token, DateTime ExpiraUtc) CrearToken(UsuarioAuthRecord usuario) => ("token", DateTime.UtcNow.AddHours(1));
}

public class ErrorLogRepositoryFalso : IErrorLogRepository
{
    public List<string> Registros { get; } = [];
    public Task RegistrarAsync(Guid correlacionId, int? usuarioId, string? metodoHttp, string? ruta, int codigoEstado, Exception ex)
    { Registros.Add("API"); return Task.CompletedTask; }
    public Task RegistrarDetalleAsync(string aplicacion, Guid correlacionId, int? usuarioId, string? metodoHttp, string? ruta, int codigoEstado, string tipoExcepcion, string mensaje, string? detalle)
    { Registros.Add(aplicacion); return Task.CompletedTask; }
}

public class EntornoFalso(string raiz) : IWebHostEnvironment
{
    public string WebRootPath { get; set; } = raiz;
    public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    public string ApplicationName { get; set; } = "MediFast.Tests";
    public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    public string ContentRootPath { get; set; } = raiz;
    public string EnvironmentName { get; set; } = "Development";
}
