using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FactoryDesktop.Models;
using FactoryDesktop.Services;

namespace FactoryDesktop.ViewModels;

public partial class EquipmentCardViewModel : ViewModelBase
{
    private readonly EquipmentService _service;
    public Equipment Equipment { get; }

    [ObservableProperty] private int selectedTabIndex;

    public List<WorkOrder> Orders { get; private set; } = new();
    public List<Schedule> Schedule { get; private set; } = new();

    public EquipmentCardViewModel(ApiClient api, Equipment eq, bool openScheduleTab = false)
    {
        _service = new EquipmentService(api);
        Equipment = eq;
        if (openScheduleTab) SelectedTabIndex = 2;
    }

    public override Task LoadAsync() => RefreshAsync();

    [RelayCommand]
    private async Task RefreshAsync()
    {
        Orders = await _service.GetOrdersAsync(Equipment.EquipmentNumber) ?? new();
        Schedule = await _service.GetScheduleAsync(Equipment.EquipmentNumber) ?? new();
        OnPropertyChanged(nameof(Orders));
        OnPropertyChanged(nameof(Schedule));
    }
}