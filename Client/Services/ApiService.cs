using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Shared.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace NYK_Blazor_Frontend.Services
{
    public class ApiService(HttpClient http, ProtectedLocalStorage storage) : IApiService
    {
        public Task<ApiResponse<T>> GetAsync<T>(string url, CancellationToken ct = default)
            => SendAsync<T>(() => SendWithTokenAsync(
                new HttpRequestMessage(HttpMethod.Get, url), ct), ct);

        public Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest body, CancellationToken ct = default)
            => SendAsync<TResponse>(() => SendWithTokenAsync(
                new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(body) }, ct), ct);

        private async Task<HttpResponseMessage> SendWithTokenAsync(
            HttpRequestMessage request, CancellationToken ct)
        {
            try
            {
                var token = await storage.GetAsync<string>("authToken");
                if (token.Success && !string.IsNullOrEmpty(token.Value))
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", token.Value);
            }
            catch (InvalidOperationException) { } // prerendering: storage not available yet

            return await http.SendAsync(request, ct);
        }

        private static async Task<ApiResponse<T>> SendAsync<T>(
            Func<Task<HttpResponseMessage>> request, CancellationToken ct)
        {
            try
            {
                using var response = await request();
                return await ReadAsync<T>(response, ct);
            }
            catch (HttpRequestException ex)      // API down, DNS, connection refused
            {
                return Fail<T>($"Could not reach the server: {ex.Message}");
            }
            catch (TaskCanceledException) when (!ct.IsCancellationRequested)   // timeout
            {
                return Fail<T>("The request timed out.");
            }
        }

        private static async Task<ApiResponse<T>> ReadAsync<T>(HttpResponseMessage response, CancellationToken ct)
        {
            try
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(cancellationToken: ct);
                if (result is not null)
                {
                    // If the API didn't set Success, fall back to the HTTP status
                    result.Success ??= response.IsSuccessStatusCode;
                    return result;
                }
            }
            catch (JsonException) { }          // empty body (204) or invalid JSON
            catch (NotSupportedException) { }  // body isn't JSON (e.g. an HTML error page)

            return response.IsSuccessStatusCode
                ? new ApiResponse<T> { Success = true }
                : Fail<T>($"Server returned {(int)response.StatusCode} {response.ReasonPhrase}");
        }

        private static ApiResponse<T> Fail<T>(string message)
            => new() { Success = false, Message = message };
    }
}