
using Models;
using Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiAlerts = CommunityToolkit.Maui.Alerts;
using SWT_project_advance_mobapp.Views;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
namespace ViewModels;

public partial class AuthenticationViewModel : ObservableObject
{
    private readonly AuthenticationService _authenticationService;

    // Sign up Inputs
    [ObservableProperty]
    private string usernameSignUp = string.Empty;

    [ObservableProperty]
    private string passwordSignUp = string.Empty;
    [ObservableProperty]
    private string emailSignUp = string.Empty;

    //Login Inputs
    [ObservableProperty]
    private string usernameLogin = string.Empty;
    [ObservableProperty]
    private string passwordLogin = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private AccountModel? currentAccount;


    // CONSTRUCTOR
    public AuthenticationViewModel()
    {
        _authenticationService = new AuthenticationService();
    }


    private async Task SignUpSuccessful()
    {



        
    }
    // SIGN UP
    [RelayCommand]
    private async Task SignUpAsync()
    {
        if (IsBusy)
            return;
        AccountModel newAccount = new AccountModel
        {
            Username =  UsernameSignUp,
            Password = PasswordSignUp,
            Email = EmailSignUp,
            CreatedAt = DateTime.UtcNow
        };
        
        var popup= new SignUpProcessingPopup(this); 
        
        Shell.Current.ShowPopup(popup);
        

        try
        {
            IsBusy = true;

            var account = await _authenticationService.SignUpAsync(newAccount);
    
            if (account == null)
            {
                await MauiAlerts.Toast.Make("Sign up failed. Please try again.").Show();
                return;
            }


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

    private async Task LogInSuccessfullAsync()
    {
        await Shell.Current.GoToAsync("//MainPage");
        await MauiAlerts.Toast.Make($"Login successful! Welcome, {CurrentAccount!.Username}.").Show();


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
                UsernameLogin,
                PasswordLogin
            );

            if (account == null)
            {
                await MauiAlerts.Toast.Make("Invalid username or password.").Show();
                return;
            }

            CurrentAccount = account;

            PasswordLogin = string.Empty;
            await LogInSuccessfullAsync();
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


    // LOGOUT
    [RelayCommand]
    private async Task  LogoutAsync()
    {
        CurrentAccount = null;

        UsernameLogin = string.Empty;
        PasswordLogin = string.Empty;

        await Task.CompletedTask;
    }
}
