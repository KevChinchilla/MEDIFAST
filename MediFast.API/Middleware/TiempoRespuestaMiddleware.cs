using System.Diagnostics;

namespace MediFast.API.Middleware;

// Mide cuánto dura cada solicitud (encabezado X-Tiempo-Respuesta-ms) y avisa si pasa de 2 s
public class TiempoRespuestaMiddleware(RequestDelegate next, ILogger<TiempoRespuestaMiddleware> logger)
{
    private const long MetaMilisegundos = 2000;

    public async Task InvokeAsync(HttpContext context)
    {
        var reloj = Stopwatch.StartNew();
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Tiempo-Respuesta-ms"] = reloj.ElapsedMilliseconds.ToString();
            return Task.CompletedTask;
        });

        await next(context);

        reloj.Stop();
        if (reloj.ElapsedMilliseconds > MetaMilisegundos)
            logger.LogWarning("Solicitud lenta: {Metodo} {Ruta} tardó {Milisegundos} ms (meta: {Meta} ms)",
                context.Request.Method, context.Request.Path, reloj.ElapsedMilliseconds, MetaMilisegundos);
    }
}
