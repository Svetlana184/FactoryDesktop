using System;
using Avalonia.Controls;
using Avalonia.Threading;
using FactoryDesktop.ViewModels;

namespace FactoryDesktop.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;
    private readonly DispatcherTimer _timer;

    public MainWindow()
    {
        InitializeComponent();
        _vm = new MainViewModel();
        DataContext = _vm;

        MenuList.SelectionChanged += async (_, _) =>
        {
            if (MenuList.SelectedItem is ListBoxItem item)
            {
                if (item.Tag?.ToString() == "dashboard")
                    await _vm.OpenDashboardCommand.ExecuteAsync(null);
                else if (item.Tag?.ToString() == "equipment")
                    await _vm.OpenEquipmentCommand.ExecuteAsync(null);
            }
        };

        MenuList.SelectedIndex = 0;

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(60) };
        _timer.Tick += async (_, _) =>
        {
            if (_vm.CurrentPage is DashboardViewModel)
                await _vm.Dashboard.RefreshCommand.ExecuteAsync(null);
        };
        _timer.Start();
    }

    private void OnLogoutClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _timer.Stop();
        var login = new LoginWindow();
        login.Show();
        Close();
    }
}