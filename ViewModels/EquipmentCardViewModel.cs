using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using FactoryDesktop.Models;
using FactoryDesktop.Services;

namespace FactoryDesktop.ViewModels;

public partial class EquipmentCardViewModel : ViewModelBase
{
    private readonly EquipmentService _service;
    private readonly Equipment _eq;

    [ObservableProperty] private int selectedTabIndex;

    public string EquipmentNumber => _eq.EquipmentNumber;
    public string Name => _eq.Name;
    public string Model => _eq.Model;
    public string ZavodNumber => _eq.ZavodNumber;
    public DateOnly? CommissionDate => _eq.CommissionDate;
    public DateOnly? WorkDate => _eq.WorkDate;
    public string? Status => _eq.Status;
    public string? PassportLink => _eq.PassportLink;
    public string Manufacturer => _eq.Manufacturer;
    public DateOnly? GarantiaDate => _eq.GarantiaDate;

    public List<WorkOrder> Orders { get; private set; } = new();
    public List<Schedule> Schedule { get; private set; } = new();

    public EquipmentCardViewModel(ApiClient api, Equipment eq, bool openScheduleTab = false)
    {
        _service = new EquipmentService(api);
        _eq = eq;
        if (openScheduleTab) SelectedTabIndex = 2;
    }

    public override Task LoadAsync() => RefreshAsync();

    [CommunityToolkit.Mvvm.Input.RelayCommand]
    private async Task RefreshAsync()
    {
        Orders = await _service.GetOrdersAsync(_eq.EquipmentNumber) ?? new();
        Schedule = await _service.GetScheduleAsync(_eq.EquipmentNumber) ?? new();
        OnPropertyChanged(nameof(Orders));
        OnPropertyChanged(nameof(Schedule));
    }
}