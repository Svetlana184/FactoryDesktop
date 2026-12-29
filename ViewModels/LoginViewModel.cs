using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FactoryDesktop.Services;

namespace FactoryDesktop.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly AuthService _auth = new();

    [ObservableProperty] private string _email = "";
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private string _error = "";
    [ObservableProperty] private bool _rememberMe;
    [ObservableProperty] private bool _isBusy;

    public event Action? LoginSucceeded;

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || !Email.Contains('@') || !Email.Contains('.'))
        {
            Error = "Введите корректный email";
            return;
        }
        if (string.IsNullOrWhiteSpace(Password) || Password.Length < 8)
        {
            Error = "Пароль должен быть не менее 8 символов";
            return;
        }

        IsBusy = true;
        Error = "";

        var res = await _auth.LoginAsync(Email.Trim(), Password);
        IsBusy = false;

        if (res is null)
        {
            Error = "Неверный email или пароль";
            return;
        }

        LoginSucceeded?.Invoke();
    }

    [RelayCommand]
    private void ForgotPassword()
    {
        // открывается модальное окно-заглушка (обрабатывается в LoginWindow)
    }
}