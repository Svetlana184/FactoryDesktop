using System;

namespace FactoryDesktop.Models;

public partial class Schedule
{
    public int Id { get; set; }

    public string EquipmentNumber { get; set; } = null!;

    public string CodeTypesTo { get; set; } = null!;

    public DateOnly PlannedDate { get; set; }

    public string Status { get; set; } = null!;

    public int? BrigadeId { get; set; }
}
