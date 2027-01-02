using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace FactoryDesktop.Services;

public class ApiClient
{
    public static ApiClient Instance { get; } = new();

    private readonly HttpClient _http;

    private ApiClient() =>
        _http = new HttpClient { BaseAddress = new Uri("http://localhost:5010/") };

    public async Task<T?> GetAsync<T>(string url)
    {
        var res = await _http.GetAsync(url);
        return await res.Content.ReadFromJsonAsync<T>();
    }

    public Task<HttpResponseMessage> PostAsync<T>(string url, T body) =>
        _http.PostAsJsonAsync(url, body);

    public Task<HttpResponseMessage> PutAsync<T>(string url, T body) =>
        _http.PutAsJsonAsync(url, body);

    public Task<HttpResponseMessage> DeleteAsync(string url) =>
        _http.DeleteAsync(url);
}