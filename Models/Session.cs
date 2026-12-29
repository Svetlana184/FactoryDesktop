namespace FactoryDesktop.Models;

public class Session
{
    public static Session Current { get; } = new();

    public string? Token { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public string WorkshopName { get; set; } = "";
    public int? WorkshopId { get; set; }
}