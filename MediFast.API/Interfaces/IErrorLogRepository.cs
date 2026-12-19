namespace MediFast.API.Interfaces;

// Guarda errores en la tabla RegistroErrores
public interface IErrorLogRepository
{
    Task RegistrarAsync(Guid correlacionId, int? usuarioId, string? metodoHttp, string? ruta, int codigoEstado, Exception ex);

    Task RegistrarDetalleAsync(string aplicacion, Guid correlacionId, int? usuarioId, string? metodoHttp, string? ruta,
        int codigoEstado, string tipoExcepcion, string mensaje, string? detalle);
}
