using System;

namespace FactoryDesktop.Models;

public partial class WorkOrder
{
    public int Id { get; set; }

    public string Number { get; set; } = null!;

    public string Types { get; set; } = null!;

    public string Prioritet { get; set; } = null!;

    public int BrigadesId { get; set; }

    public int UsersId { get; set; }

    public string Description { get; set; } = null!;

    public string? Reason { get; set; }

    public DateOnly? DateOfStart { get; set; }

    public DateOnly? DateOfEnd { get; set; }

    public DateOnly? RealDateOfStart { get; set; }

    public DateOnly? RealDateOfEnd { get; set; }

    public string? Report { get; set; }

    public int? DowntimeHours { get; set; }

    public string EquipmentNumber { get; set; } = null!;
}