using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using FactoryDesktop.ViewModels;

namespace FactoryDesktop.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        var vm = new LoginViewModel();
        DataContext = vm;
        vm.LoginSucceeded += OnLoginSucceeded;
    }

    private void OnLoginSucceeded()
    {
        var main = new MainWindow();
        main.Show();
        Close();
    }

    private async void OnForgotPasswordClick(object? sender, RoutedEventArgs e)
    {
        var dialog = new Window
        {
            Title = "Восстановление пароля",
            Width = 400,
            Height = 180,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false,
            Content = new StackPanel
            {
                Margin = new Avalonia.Thickness(24),
                Spacing = 16,
                Children =
                {
                    new TextBlock
                    {
                        Text = "Для восстановления пароля обратитесь к администратору системы",
                        TextWrapping = TextWrapping.Wrap
                    },
                    new Button
                    {
                        Content = "Закрыть",
                        HorizontalAlignment = HorizontalAlignment.Right
                    }
                }
            }
        };

        if (dialog.Content is StackPanel sp && sp.Children[1] is Button btn)
            btn.Click += (_, _) => dialog.Close();

        await dialog.ShowDialog(this);
    }
}