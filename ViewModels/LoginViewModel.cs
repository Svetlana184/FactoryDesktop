using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FactoryDesktop.Services;
using FactoryDesktop.Views;
using MsBox.Avalonia;

namespace FactoryDesktop.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly AuthService _auth = new();
    private readonly LoginWindow _loginWindow;

    [ObservableProperty] private string email = "";
    [ObservableProperty] private string password = "";

    public LoginViewModel(LoginWindow loginWindow) => _loginWindow = loginWindow;

    [RelayCommand]
    private async Task Login()
    {
        if (string.IsNullOrWhiteSpace(Email) || !Email.Contains('@') || !Email.Contains('.')
            || string.IsNullOrWhiteSpace(Password) || Password.Length < 8)
        {
            await MessageBoxManager.GetMessageBoxStandard(
                "Ошибка ввода", "Введите корректный email и пароль (от 8 символов)").ShowAsync();
            return;
        }

        var res = await _auth.LoginAsync(Email, Password);
        if (res is null)
        {
            await MessageBoxManager.GetMessageBoxStandard(
                "Ошибка входа", "Неверный email или пароль").ShowAsync();
            return;
        }

        new MainWindow().Show();
        _loginWindow.Close();
    }

    [RelayCommand]
    private Task ForgotPassword() =>
        MessageBoxManager.GetMessageBoxStandard(
            "Информация", "Для восстановления пароля обратитесь к администратору системы").ShowAsync();
}