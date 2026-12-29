using Avalonia.Controls;
using Avalonia.Interactivity;
using FactoryDesktop.Models;
using FactoryDesktop.Services;
using FactoryDesktop.ViewModels;

namespace FactoryDesktop.Views;

public partial class EquipmentCardWindow : Window
{
    private readonly EquipmentCardViewModel _vm;

    public EquipmentCardWindow(ApiClient api, Equipment eq, bool openScheduleTab = false)
    {
        InitializeComponent();
        _vm = new EquipmentCardViewModel(api, eq, openScheduleTab);
        DataContext = _vm;
        Opened += async (_, _) => await _vm.LoadAsync();
    }

    private async void OnCreateOrderClick(object? sender, RoutedEventArgs e)
    {
        var dlg = new Window
        {
            Title = "Создать заявку",
            Width = 420, Height = 180,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new TextBlock
            {
                Margin = new Avalonia.Thickness(24),
                Text = "Создание заявки через API пока не реализовано (эндпоинт POST /workorder отсутствует).",
                TextWrapping = Avalonia.Media.TextWrapping.Wrap
            }
        };
        await dlg.ShowDialog(this);
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}