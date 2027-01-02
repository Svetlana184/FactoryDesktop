using System;
using System.Linq;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using FactoryDesktop.Models;
using FactoryDesktop.Services;

namespace FactoryDesktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ApiClient Api { get; } = ApiClient.Instance;
    public DashboardViewModel Dashboard { get; }
    public EquipmentViewModel Equipment { get; }

    [ObservableProperty] private int selectedMenuIndex;
    [ObservableProperty] private ViewModelBase? currentPage;
    [ObservableProperty] private string userInfo = "";
    [ObservableProperty] private string workshop = "";
    [ObservableProperty] private string role = "";

    public string Initials => string.Concat(
        Session.Current.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2).Select(s => s[0])).ToUpper();

    public MainViewModel(Window owner)
    {
        Dashboard = new DashboardViewModel(Api);
        Equipment = new EquipmentViewModel(Api){ Owner = owner };
        UserInfo = Session.Current.FullName;
        Workshop = Session.Current.WorkshopName;
        Role = Session.Current.Role;
        CurrentPage = Dashboard;
        _ = Dashboard.LoadAsync();
    }

    partial void OnSelectedMenuIndexChanged(int value)
    {
        CurrentPage = value == 0 ? Dashboard : Equipment;
        _ = CurrentPage.LoadAsync();
    }
}