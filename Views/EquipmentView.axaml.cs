using Avalonia.Controls;
using Avalonia.Input;
using FactoryDesktop.ViewModels;

namespace FactoryDesktop.Views;

public partial class EquipmentView : UserControl
{
    public EquipmentView() => InitializeComponent();

    private void OnRowDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (DataContext is EquipmentViewModel vm && vm.SelectedEquipment is not null)
            vm.OpenCardCommand.Execute(vm.SelectedEquipment);
    }
}