using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MediFast.Web.Services;

public class MediFastApiClient(HttpClient http, IHttpContextAccessor accessor, IConfiguration configuration, ILogger<MediFastApiClient> logger) : IMediFastApiClient
{
    public const string TokenItemKey = "MediFastTokenActual";

    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Task<ApiResponse<T>> GetAsync<T>(string url) => SendAsync<object, T>(HttpMethod.Get, url, null);
    public Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest request) => SendAsync<TRequest, TResponse>(HttpMethod.Post, url, request);
    public Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest request) => SendAsync<TRequest, TResponse>(HttpMethod.Put, url, request);

    public async Task RegistrarErrorWebAsync(object error)
    {
        var clave = configuration["ApiSettings:ClaveRegistroErrores"];
        if (string.IsNullOrWhiteSpace(clave)) return;
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "api/errores/web") { Content = JsonContent.Create(error) };
            request.Headers.Add("X-MediFast-Clave", clave);
            using var response = await http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                logger.LogWarning("El API no registró el error de la Web (HTTP {Codigo}).", (int)response.StatusCode);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // Si el API no responde, el error queda solo en el log
            logger.LogWarning(ex, "No fue posible enviar el error de la Web al API.");
        }
    }

    private async Task<ApiResponse<TResponse>> SendAsync<TRequest, TResponse>(HttpMethod method, string url, TRequest? body)
    {
        using var request = new HttpRequestMessage(method, url);
        if (body is not null) request.Content = JsonContent.Create(body);

        // En el login la cookie todavía no existe, por eso se usa Items
        var contexto = accessor.HttpContext;
        var token = contexto?.Items[TokenItemKey] as string ?? contexto?.Request.Cookies["MediFastToken"];
        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            using var response = await http.SendAsync(request);
            var raw = await response.Content.ReadAsStringAsync();
            var result = new ApiResponse<TResponse> { Success = response.IsSuccessStatusCode, StatusCode = (int)response.StatusCode };

            if (response.IsSuccessStatusCode)
            {
                if (!string.IsNullOrWhiteSpace(raw))
                    result.Data = JsonSerializer.Deserialize<TResponse>(raw, _jsonOptions);
                result.Message = ExtraerMensaje(raw);
                return result;
            }

            result.Message = ExtraerMensaje(raw);
            if (string.IsNullOrWhiteSpace(result.Message))
                result.Message = result.StatusCode switch
                {
                    401 => "Su sesión expiró. Inicie sesión de nuevo para continuar.",
                    403 => "No tiene permisos para realizar esta acción.",
                    404 => "No encontramos la información solicitada.",
                    _ => "No fue posible completar la operación."
                };
            return result;
        }
        catch (HttpRequestException)
        {
            return new ApiResponse<TResponse> { Success = false, StatusCode = 503, Message = "No es posible conectar con el servicio en este momento. Intente más tarde." };
        }
        catch (TaskCanceledException)
        {
            return new ApiResponse<TResponse> { Success = false, StatusCode = 504, Message = "El servicio tardó demasiado en responder." };
        }
    }

    private string ExtraerMensaje(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        try
        {
            using var doc = JsonDocument.Parse(raw);
            if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                doc.RootElement.TryGetProperty("errors", out var errores) && errores.ValueKind == JsonValueKind.Object)
                foreach (var campo in errores.EnumerateObject())
                    if (campo.Value.ValueKind == JsonValueKind.Array && campo.Value.GetArrayLength() > 0)
                        return campo.Value[0].GetString() ?? string.Empty;
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return string.Empty;
            foreach (var nombre in new[] { "mensaje", "detail", "title" })
                if (doc.RootElement.TryGetProperty(nombre, out var prop) && prop.ValueKind == JsonValueKind.String)
                    return prop.GetString() ?? string.Empty;
        }
        catch (JsonException) { /* La respuesta no era JSON: se usa el mensaje genérico. */ }
        return string.Empty;
    }
}
