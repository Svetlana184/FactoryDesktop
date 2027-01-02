using System.Text.Json.Serialization;

namespace FactoryDesktop.Models;

public class LoginRequest
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = "";

    [JsonPropertyName("hashPassword")]
    public string HashPassword { get; set; } = "";
}

public class LoginResponse
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = "";

    [JsonPropertyName("email")]
    public string Email { get; set; } = "";

    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = "";

    [JsonPropertyName("middle_name")]
    public string MiddleName { get; set; } = "";

    [JsonPropertyName("surname")]
    public string Surname { get; set; } = "";

    [JsonPropertyName("role")]
    public string? Role { get; set; } = "";

    [JsonPropertyName("workshop")]
    public string? Workshop { get; set; } = "";

    [JsonPropertyName("workshop_id")]
    public int? WorkshopId { get; set; }
}