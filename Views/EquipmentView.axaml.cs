using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using FactoryDesktop.Models;
using FactoryDesktop.ViewModels;

namespace FactoryDesktop.Views;

public partial class EquipmentView : UserControl
{
    public EquipmentView() => InitializeComponent();

    private async void OnAddClick(object? sender, RoutedEventArgs e)
    {
        var vm = (EquipmentViewModel)DataContext!;
        var dlg = new EquipmentFormWindow(vm.GetApi(), null);
        await dlg.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
        if (dlg.Saved) await vm.RefreshCommand.ExecuteAsync(null);
    }

    private async void OnEditClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: Equipment eq }) return;
        var vm = (EquipmentViewModel)DataContext!;
        var dlg = new EquipmentFormWindow(vm.GetApi(), eq);
        await dlg.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
        if (dlg.Saved) await vm.RefreshCommand.ExecuteAsync(null);
    }

    private async void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: Equipment eq }) return;
        var vm = (EquipmentViewModel)DataContext!;
        await vm.DeleteCommand.ExecuteAsync(eq);
    }

    private async void OnHistoryClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: Equipment eq }) return;
        var vm = (EquipmentViewModel)DataContext!;
        var dlg = new EquipmentCardWindow(vm.GetApi(), eq, openScheduleTab: true);
        await dlg.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
    }

    private async void OnRowDoubleTapped(object? sender, TappedEventArgs e)
    {
        var vm = (EquipmentViewModel)DataContext!;
        if (vm.SelectedEquipment is null) return;
        var dlg = new EquipmentCardWindow(vm.GetApi(), vm.SelectedEquipment);
        await dlg.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
    }
}