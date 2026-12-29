using System;

namespace FactoryDesktop.Models;

public class LoginRequest
{
    public string Email { get; set; } = "";
    public string HashPassword { get; set; } = "";
};

public class LoginResponse{
    public string AccessToken { get; set; } = "";
    public string Email { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string MiddleName { get; set; } = "";
    public string Surname { get; set; } = "";
    public string? Role { get; set; } = "";
    public string? Workshop { get; set; } = "";
    public int? WorkshopId { get; set; }
};