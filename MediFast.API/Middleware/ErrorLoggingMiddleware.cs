using MediFast.API.Interfaces;
using System.Security.Claims;

namespace MediFast.API.Middleware;

public class ErrorLoggingMiddleware(RequestDelegate next, ILogger<ErrorLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context, IErrorLogRepository repository)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var correlacionId = Guid.NewGuid();
            int? usuarioId = null;
            if (int.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) usuarioId = id;

            logger.LogError(ex, "Error no controlado. CorrelacionId: {CorrelacionId}", correlacionId);
            try
            {
                await repository.RegistrarAsync(correlacionId, usuarioId, context.Request.Method, context.Request.Path, 500, ex);
            }
            catch (Exception errorDeAuditoria)
            {
                // Si falla el registro en la BD igual se devuelve una respuesta
                logger.LogError(errorDeAuditoria, "No fue posible registrar la excepción {CorrelacionId}", correlacionId);
            }

            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/problem+json";
                await context.Response.WriteAsJsonAsync(new
                {
                    title = "Ocurrió un problema inesperado.",
                    status = 500,
                    detail = $"Intente de nuevo. Si continúa, comparta este código con soporte: {correlacionId}",
                    correlacionId
                });
            }
        }
    }
}
