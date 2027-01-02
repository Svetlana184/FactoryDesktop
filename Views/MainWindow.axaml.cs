using Avalonia.Controls;
using FactoryDesktop.ViewModels;

namespace FactoryDesktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel(this);
    }
}