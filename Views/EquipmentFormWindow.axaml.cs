using Avalonia.Controls;
using Avalonia.Interactivity;
using FactoryDesktop.Models;
using FactoryDesktop.Services;
using FactoryDesktop.ViewModels;

namespace FactoryDesktop.Views;

public partial class EquipmentFormWindow : Window
{

    public EquipmentFormWindow(ApiClient api, Equipment? existing)
    {
        InitializeComponent();
        DataContext = new EquipmentFormViewModel(api, this, existing);
    }
}