using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FactoryDesktop.Models;
using FactoryDesktop.Services;
using System.Linq;

namespace FactoryDesktop.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly EquipmentService _equipmentService;
    private readonly WorkOrderService _ordersService;
    private readonly ScheduleService _scheduleService;
    private readonly BrigadeService _brigadeService;

    [ObservableProperty] private int totalEquipment;
    [ObservableProperty] private int inRepair;
    [ObservableProperty] private int activeOrders;
    [ObservableProperty] private int overdueOrders;
    [ObservableProperty] private int todayOrders;
    [ObservableProperty] private double avgDays;
    [ObservableProperty] private bool isBusy;

    public List<WorkOrder> ActiveOrdersList { get; private set; } = new();
    public List<Schedule> UpcomingSchedule { get; private set; } = new();
    public Dictionary<int, string> BrigadeNames { get; private set; } = new();
    public Dictionary<string, string> EquipmentNames { get; private set; } = new();

    public DashboardViewModel(ApiClient api)
    {
        _equipmentService = new EquipmentService(api);
        _ordersService = new WorkOrderService(api);
        _scheduleService = new ScheduleService(api);
        _brigadeService = new BrigadeService(api);
    }

    public override Task LoadAsync() => RefreshAsync();

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsBusy = true;

        var equipment = await _equipmentService.GetAllAsync() ?? new();
        var orders = await _ordersService.GetAllAsync() ?? new();
        var schedules = await _scheduleService.GetAllAsync() ?? new();
        var brigades = await _brigadeService.GetAllAsync() ?? new();

        var myEq = equipment
            .Where(e => Session.Current.WorkshopId == null || e.WorkshopId == Session.Current.WorkshopId)
            .ToList();
        var myEqNumbers = myEq.Select(e => e.EquipmentNumber).ToHashSet();

        EquipmentNames = myEq.ToDictionary(e => e.EquipmentNumber, e => e.Name);
        BrigadeNames = brigades.ToDictionary(b => b.CodeBrigade, b => b.Name);

        var myOrders = orders.Where(o => myEqNumbers.Contains(o.EquipmentNumber)).ToList();
        var mySchedules = schedules.Where(s => myEqNumbers.Contains(s.EquipmentNumber)).ToList();

        var today = DateOnly.FromDateTime(DateTime.Today);

        TotalEquipment = myEq.Count;
        InRepair = myEq.Count(e => e.Status == "в ремонте");

        ActiveOrdersList = myOrders
            .Where(o => o.RealDateOfEnd == null)
            .OrderByDescending(o => o.Id)
            .Take(10)
            .ToList();
        ActiveOrders = myOrders.Count(o => o.RealDateOfEnd == null);
        OverdueOrders = myOrders.Count(o => o.DateOfEnd < today && o.RealDateOfEnd == null);
        TodayOrders = myOrders.Count(o => o.DateOfStart == today);

        var closed = myOrders
            .Where(o => o.RealDateOfStart != null && o.RealDateOfEnd != null)
            .Select(o => o.RealDateOfEnd!.Value.DayNumber - o.RealDateOfStart!.Value.DayNumber)
            .ToList();
        AvgDays = closed.Count == 0 ? 0 : closed.Average();

        UpcomingSchedule = mySchedules
            .Where(s => s.PlannedDate >= today && s.PlannedDate <= today.AddDays(7))
            .OrderBy(s => s.PlannedDate)
            .Take(7)
            .ToList();

        OnPropertyChanged(nameof(ActiveOrdersList));
        OnPropertyChanged(nameof(UpcomingSchedule));

        IsBusy = false;
    }
}