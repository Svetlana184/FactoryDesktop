using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FactoryDesktop.Models;

namespace FactoryDesktop.Services;

public class AuthService
{
    private readonly ApiClient _api = ApiClient.Instance;

    public async Task<LoginResponse?> LoginAsync(string email, string password)
    {
        var res = await _api.PostAsync("api/login",
            new LoginRequest { Email = email, HashPassword = password });
        if (!res.IsSuccessStatusCode) return null;

        var login = await res.Content.ReadFromJsonAsync<LoginResponse>();
        if (login is null) return null;

        Session.Current.Email = login.Email;
        Session.Current.FullName = $"{login.Surname} {login.FirstName} {login.MiddleName}".Trim();
        Session.Current.Role = login.Role ?? "";
        Session.Current.WorkshopName = login.Workshop ?? "";
        Session.Current.WorkshopId = login.WorkshopId;
        return login;
    }
}