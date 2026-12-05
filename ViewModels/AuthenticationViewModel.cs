
using Models;
using Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiAlerts = CommunityToolkit.Maui.Alerts;
namespace ViewModels;

public partial class AuthenticationViewModel : ObservableObject
{
    private readonly AuthenticationService _authenticationService;

    // FORM DATA
    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;
    [ObservableProperty]
    private string email = string.Empty;


    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private AccountModel? currentAccount;


    // CONSTRUCTOR
    public AuthenticationViewModel()
    {
        _authenticationService = new AuthenticationService();
    }

    
    // SIGN UP
    [RelayCommand]
    private async Task SignUpAsync()
    {
        AccountModel newAccount = new AccountModel
        {
            Username = Username,
            Password = Password,
            Email = Email,
            CreatedAt = DateTime.UtcNow
        };
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;

            var account = await _authenticationService.SignUpAsync(newAccount);

            if (account == null)
            {
                await MauiAlerts.Toast.Make("Sign up failed. Please try again.").Show();
                return;
            }

            await MauiAlerts.Toast.Make("Sign up successful!").Show();
            Password = string.Empty;
        }
        catch (Exception ex)
        {
            await MauiAlerts.Toast.Make($"Error: {ex.Message}").Show();
            System.Diagnostics.Debug.WriteLine($"Message: {ex.Message}");
           

        }
        finally
        {
            IsBusy = false;
        }
    }


    // LOGIN
    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;

            var account = await _authenticationService.LoginAsync(
                Username,
                Password
            );

            if (account == null)
            {
                await MauiAlerts.Toast.Make("Invalid username or password.").Show();
                return;
            }

            CurrentAccount = account;
            await MauiAlerts.Toast.Make($"Login successful! Welcome, {account.Username}.").Show();

            Password = string.Empty;
        }
        catch (Exception ex)
        {
            await MauiAlerts.Toast.Make($"Error: {ex.Message}").Show();
        }
        finally
        {
            IsBusy = false;
        }
    }


    // LOGOUT
    [RelayCommand]
    private async Task  LogoutAsync()
    {
        CurrentAccount = null;

        Username = string.Empty;
        Password = string.Empty;

        await Task.CompletedTask;
    }
}
