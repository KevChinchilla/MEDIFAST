using Dapper;
using MediFast.API.Interfaces;
using System.Data;

namespace MediFast.API.Repositories;

public class ErrorLogRepository(ISqlConnectionFactory factory) : IErrorLogRepository
{
    public Task RegistrarAsync(Guid correlacionId, int? usuarioId, string? metodoHttp, string? ruta, int codigoEstado, Exception ex) =>
        RegistrarDetalleAsync("API", correlacionId, usuarioId, metodoHttp, ruta, codigoEstado,
            ex.GetType().FullName ?? ex.GetType().Name, ex.Message, ex.ToString());

    public async Task RegistrarDetalleAsync(string aplicacion, Guid correlacionId, int? usuarioId, string? metodoHttp, string? ruta,
        int codigoEstado, string tipoExcepcion, string mensaje, string? detalle)
    {
        try
        {
            await using var cn = factory.CreateConnection();
            await cn.ExecuteAsync("sp_Error_Registrar", new
            {
                Aplicacion = aplicacion,
                CorrelacionId = correlacionId,
                UsuarioId = usuarioId,
                MetodoHttp = metodoHttp,
                Ruta = ruta,
                CodigoEstado = codigoEstado,
                TipoExcepcion = Recortar(tipoExcepcion, 200),
                Mensaje = Recortar(mensaje, 2000),
                Detalle = detalle
            }, commandType: CommandType.StoredProcedure);
        }
        catch (Exception)
        {
            // Si falla el registro no se debe tapar el error original
        }
    }

    private static string Recortar(string texto, int maximo) => texto.Length > maximo ? texto[..maximo] : texto;
}
