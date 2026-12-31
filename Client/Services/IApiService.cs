using Shared.Models;

namespace NYK_Blazor_Frontend.Services
{
    public interface IApiService
    {
        Task<ApiResponse<T?>> GetAsync<T>(string url, CancellationToken ct = default);
        Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest body, CancellationToken ct = default);
    }

}
