using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;

namespace MediFast.API.Filters;

// THROW 50xxx -> 400 con el mensaje, y llave duplicada -> 409
public class SqlNegocioExceptionFilter(ILogger<SqlNegocioExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not SqlException ex)
            return;

        if (ex.Number is >= 50000 and <= 59999)
        {
            logger.LogInformation("Regla de negocio {Codigo}: {Mensaje}", ex.Number, ex.Message);
            context.Result = new BadRequestObjectResult(new { mensaje = ex.Message, codigo = ex.Number });
            context.ExceptionHandled = true;
        }
        else if (ex.Number is 2601 or 2627)
        {
            context.Result = new ConflictObjectResult(new { mensaje = "Ya existe un registro con ese nombre o código.", codigo = ex.Number });
            context.ExceptionHandled = true;
        }
    }
}
