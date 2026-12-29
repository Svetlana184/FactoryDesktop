using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FactoryDesktop.Models;
using FactoryDesktop.Services;

namespace FactoryDesktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ApiClient Api { get; } = new();

    public DashboardViewModel Dashboard { get; }
    public EquipmentViewModel Equipment { get; }

    [ObservableProperty] private ViewModelBase currentPage;
    [ObservableProperty] private string userInfo = "";
    [ObservableProperty] private string workshop = "";
    [ObservableProperty] private string role = "";

    public string Initials => string.Concat(
    Session.Current.FullName.Split(' ', System.StringSplitOptions.RemoveEmptyEntries)
        .Take(2).Select(s => s[0])).ToUpper();

    public MainViewModel()
    {
        Dashboard = new DashboardViewModel(Api);
        Equipment = new EquipmentViewModel(Api);
        currentPage = Dashboard;

        UserInfo = Session.Current.FullName;
        Workshop = Session.Current.WorkshopName;
        Role = Session.Current.Role;
    }

    [RelayCommand]
    private async Task OpenDashboardAsync()
    {
        CurrentPage = Dashboard;
        await Dashboard.LoadAsync();
    }

    [RelayCommand]
    private async Task OpenEquipmentAsync()
    {
        CurrentPage = Equipment;
        await Equipment.LoadAsync();
    }
}