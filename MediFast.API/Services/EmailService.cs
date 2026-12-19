using MailKit.Net.Smtp;
using MailKit.Security;
using MediFast.API.Interfaces;
using MimeKit;

namespace MediFast.API.Services;

public class EmailService(IConfiguration configuration, ILogger<EmailService> logger) : IEmailService
{
    public async Task<(bool Enviado, string? Error)> EnviarAsync(string destino, string asunto, string html)
    {
        var host = configuration["Email:Host"] ?? "smtp.gmail.com";
        var port = int.TryParse(configuration["Email:Port"], out var p) ? p : 587;
        var usarStartTls = !bool.TryParse(configuration["Email:UseStartTls"], out var tls) || tls;
        var user = configuration["Email:User"];
        var password = configuration["Email:Password"];
        var from = configuration["Email:FromAddress"];
        var fromName = configuration["Email:FromName"] ?? "MediFast";

        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(from))
        {
            const string mensaje = "SMTP no configurado. Configure Email:User, Email:Password y Email:FromAddress mediante secretos de usuario.";
            logger.LogWarning(mensaje);
            return (false, mensaje);
        }

        if (string.IsNullOrWhiteSpace(destino))
            return (false, "El destinatario del correo está vacío.");

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromName, from));
            message.To.Add(MailboxAddress.Parse(destino));
            message.Subject = asunto;
            message.Body = new BodyBuilder { HtmlBody = html }.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(host, port, usarStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto);
            await client.AuthenticateAsync(user, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
            return (true, null);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "No fue posible enviar correo a {Destino}", destino);
            return (false, ex.Message);
        }
    }
}
