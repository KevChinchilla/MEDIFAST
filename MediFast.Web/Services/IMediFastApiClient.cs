namespace MediFast.Web.Services;

public interface IMediFastApiClient
{
    Task<ApiResponse<T>> GetAsync<T>(string url);
    Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest request);
    Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest request);
    Task RegistrarErrorWebAsync(object error);
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}
