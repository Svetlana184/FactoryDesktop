using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FactoryDesktop.Models;

namespace FactoryDesktop.Services;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient()
    {
        _http = new HttpClient { BaseAddress = new System.Uri("http://localhost:5010/") };
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public void SetToken(string token)
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<T?> GetAsync<T>(string url)
    {
        var res = await _http.GetAsync(url);
        if (!res.IsSuccessStatusCode) return default;
        return await res.Content.ReadFromJsonAsync<T>();
    }

    public async Task<HttpResponseMessage> PostAsync<T>(string url, T body) =>
        await _http.PostAsJsonAsync(url, body);

    public async Task<HttpResponseMessage> PutAsync<T>(string url, T body) =>
        await _http.PutAsJsonAsync(url, body);

    public async Task<HttpResponseMessage> DeleteAsync(string url) =>
        await _http.DeleteAsync(url);
}