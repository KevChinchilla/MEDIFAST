using MediFast.Web.Services;

namespace MediFast.Web.Middleware;

// Atrapa los errores de la Web, los manda al API para guardarlos y muestra la página de error
public class WebErrorMiddleware(RequestDelegate next, ILogger<WebErrorMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context, IMediFastApiClient api)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var correlacionId = Guid.NewGuid();
            logger.LogError(ex, "Error WEB. CorrelacionId: {CorrelacionId}", correlacionId);

            int? usuarioId = int.TryParse(context.Session.GetString("UsuarioId"), out var id) ? id : null;
            await api.RegistrarErrorWebAsync(new
            {
                CorrelacionId = correlacionId,
                UsuarioId = usuarioId,
                MetodoHttp = context.Request.Method,
                Ruta = context.Request.Path.Value,
                TipoExcepcion = ex.GetType().FullName ?? ex.GetType().Name,
                Mensaje = ex.Message,
                Detalle = ex.ToString()
            });

            if (!context.Response.HasStarted)
            {
                context.Session.SetString("ErrorCorrelacionId", correlacionId.ToString());
                context.Response.Redirect("/Home/Error");
            }
        }
    }
}
