using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FactoryDesktop.Models;
using FactoryDesktop.Services;

namespace FactoryDesktop.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly ApiClient _api;
    private DispatcherTimer? _timer;

    [ObservableProperty] private int totalEquipment;
    [ObservableProperty] private int inRepair;
    [ObservableProperty] private int activeOrders;
    [ObservableProperty] private int overdueOrders;
    [ObservableProperty] private int todayOrders;
    [ObservableProperty] private double avgDays;

    public List<WorkOrder> ActiveOrdersList { get; private set; } = new();
    public List<Schedule> UpcomingSchedule { get; private set; } = new();

    public DashboardViewModel(ApiClient api) => _api = api;

    public override Task LoadAsync()
    {
        if (_timer is null)
        {
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(60) };
            _timer.Tick += async (_, _) => await RefreshAsync();
            _timer.Start();
        }
        return RefreshAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        var equipment = await _api.GetAsync<List<Equipment>>("api/equipment");
        var orders = await _api.GetAsync<List<WorkOrder>>("workorder");
        var schedules = await _api.GetAsync<List<Schedule>>("schedule");

        var myEq = equipment
            .Where(e => Session.Current.WorkshopId == null || e.WorkshopId == Session.Current.WorkshopId)
            .ToList();
        var myEqNumbers = myEq.Select(e => e.EquipmentNumber).ToHashSet();
        var myOrders = orders.Where(o => myEqNumbers.Contains(o.EquipmentNumber)).ToList();
        var mySchedules = schedules.Where(s => myEqNumbers.Contains(s.EquipmentNumber)).ToList();

        var today = DateOnly.FromDateTime(DateTime.Today);

        TotalEquipment = myEq.Count;
        InRepair = myEq.Count(e => e.Status == "в ремонте");
        ActiveOrdersList = myOrders.Where(o => o.RealDateOfEnd == null).OrderByDescending(o => o.Id).Take(10).ToList();
        ActiveOrders = myOrders.Count(o => o.RealDateOfEnd == null);
        OverdueOrders = myOrders.Count(o => o.DateOfEnd < today && o.RealDateOfEnd == null);
        TodayOrders = myOrders.Count(o => o.DateOfStart == today);
        AvgDays = myOrders
            .Where(o => o.RealDateOfStart != null && o.RealDateOfEnd != null)
            .Select(o => o.RealDateOfEnd!.Value.DayNumber - o.RealDateOfStart!.Value.DayNumber)
            .DefaultIfEmpty(0).Average();
        UpcomingSchedule = mySchedules
            .Where(s => s.PlannedDate >= today && s.PlannedDate <= today.AddDays(7))
            .OrderBy(s => s.PlannedDate).Take(7).ToList();

        OnPropertyChanged(nameof(ActiveOrdersList));
        OnPropertyChanged(nameof(UpcomingSchedule));
    }
}