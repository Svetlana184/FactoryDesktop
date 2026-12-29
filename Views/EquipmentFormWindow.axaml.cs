using Avalonia.Controls;
using Avalonia.Interactivity;
using FactoryDesktop.Models;
using FactoryDesktop.Services;
using FactoryDesktop.ViewModels;

namespace FactoryDesktop.Views;

public partial class EquipmentFormWindow : Window
{
    public bool Saved { get; private set; }

    public EquipmentFormWindow(ApiClient api, Equipment? existing)
    {
        InitializeComponent();
        var vm = new EquipmentFormViewModel(api, existing);
        DataContext = vm;
        vm.Saved += () =>
        {
            Saved = true;
            Close();
        };
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e) => Close();
}