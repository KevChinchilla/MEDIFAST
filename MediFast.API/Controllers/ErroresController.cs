using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using MediFast.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediFast.API.Controllers;

// Recibe los errores de la Web y los guarda en RegistroErrores. Pide la clave del encabezado X-MediFast-Clave
[ApiController]
[Route("api/errores")]
public class ErroresController(IErrorLogRepository errores, IConfiguration configuration) : ControllerBase
{
    public const string EncabezadoClave = "X-MediFast-Clave";

    [HttpPost("web")]
    [AllowAnonymous]
    public async Task<IActionResult> RegistrarErrorWeb(ErrorWebRequest request)
    {
        var clave = configuration["RegistroErrores:ClaveWeb"];
        var recibida = Request.Headers[EncabezadoClave].ToString();
        if (string.IsNullOrWhiteSpace(clave) || !ClavesIguales(clave, recibida))
            return Unauthorized();

        await errores.RegistrarDetalleAsync("WEB", request.CorrelacionId, request.UsuarioId, request.MetodoHttp, request.Ruta,
            500, request.TipoExcepcion, request.Mensaje, request.Detalle);
        return NoContent();
    }

    private static bool ClavesIguales(string esperada, string recibida) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(esperada), Encoding.UTF8.GetBytes(recibida));
}

public class ErrorWebRequest
{
    public Guid CorrelacionId { get; set; }
    public int? UsuarioId { get; set; }
    [StringLength(10)] public string? MetodoHttp { get; set; }
    [StringLength(300)] public string? Ruta { get; set; }
    [Required, StringLength(200)] public string TipoExcepcion { get; set; } = string.Empty;
    [Required, StringLength(2000)] public string Mensaje { get; set; } = string.Empty;
    public string? Detalle { get; set; }
}
