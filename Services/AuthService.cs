using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Linq;
using FactoryDesktop.Models;

namespace FactoryDesktop.Services;

public class AuthService
{
    private readonly ApiClient _api = new();

    public ApiClient Api => _api;

    public async Task<LoginResponse?> LoginAsync(string email, string password)
    {
        var req = new LoginRequest{Email = email, HashPassword = password};
        var res = await _api.PostAsync("api/login", req);
        if (!res.IsSuccessStatusCode) return null;

        var login = await res.Content.ReadFromJsonAsync<LoginResponse>();
        if (login is null) return null;

        Session.Current.Token = login.AccessToken;
        Session.Current.Email = login.Email;
        Session.Current.FullName = $"{login.Surname} {login.FirstName} {login.MiddleName}".Trim();
        Session.Current.Role = login.Role ?? "";
        Session.Current.WorkshopName = login.Workshop ?? "";
        Session.Current.WorkshopId = login?.WorkshopId ?? null;

        return login;
    }
}