namespace MediFast.API.Interfaces;

public interface IEmailService
{
    Task<(bool Enviado, string? Error)> EnviarAsync(string destino, string asunto, string html);
}
