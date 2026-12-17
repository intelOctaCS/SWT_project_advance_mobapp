
using Models;
using Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiAlerts = CommunityToolkit.Maui.Alerts;
using SWT_project_advance_mobapp.Views;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using Repositories;
using Microsoft.IdentityModel.Tokens;
#if ANDROID
using Android.Accounts;
#endif
namespace ViewModels;

public partial class AuthenticationViewModel : ObservableObject
{
    // Border colors for the sign-up inputs: normal border, or red on error.
    private static readonly Color NormalBoxColor = Color.FromArgb("#2B3022");
    private static readonly Color ErrorBoxColor = Color.FromArgb("#FF6B6B");

    private readonly AuthenticationService _authenticationService;
     private AccountRepository _accountRepository ;
    // Sign up Inputs
    [ObservableProperty]
    private string usernameSignUp = string.Empty;

    [ObservableProperty]
    private string passwordSignUp = string.Empty;

    [ObservableProperty]
    private string emailSignUp = string.Empty;

    [ObservableProperty]
    private bool isUsernameSignUpValid;

    [ObservableProperty]
    private bool isPasswordSignUpValid;

    [ObservableProperty]
    private bool isEmailSignUpValid ;
    [ObservableProperty]
    private string usernameSignUpMessage = string.Empty;
    [ObservableProperty]
    private Color usernameSignUpBox= NormalBoxColor;
    [ObservableProperty]
    private string passwordSignUpMessage = string.Empty;
    [ObservableProperty]
    private Color passwordSignUpBox = NormalBoxColor;
    [ObservableProperty]
    private string emailSignUpMessage = string.Empty;
    [ObservableProperty]
    private Color emailSignUpBox = NormalBoxColor;

    //Login Inputs
    [ObservableProperty]
    private string emailLogin = string.Empty;
    [ObservableProperty]
    private string passwordLogin = string.Empty;
    [ObservableProperty]
    private bool rememberMe;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string message;

    [ObservableProperty]
    private bool isSignedUp;

    [ObservableProperty]
    private AccountModel? currentAccount;


    // CONSTRUCTOR
    public AuthenticationViewModel()
    {
        _authenticationService = new AuthenticationService();
        _accountRepository = new AccountRepository();
    }

    [ObservableProperty]
    private bool isLoginVisible = true;
    [ObservableProperty]
    private bool isSignUpVisible = false;
    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("//WelcomePage");
    }

    [RelayCommand]
    private async Task SocialLoginAsync(string? provider)
    {
        await MauiAlerts.Toast.Make($"{provider} sign-in is coming soon.").Show();
    }

    [RelayCommand]
    private void ShowLogin()
    {
        IsLoginVisible=true;
        IsSignUpVisible=false;
    }
    [RelayCommand]
    private void ShowSignUp()
    {
        UsernameSignUp = string.Empty;
        EmailSignUp=string.Empty;
        PasswordSignUp=string.Empty;
        IsLoginVisible=false;
        IsSignUpVisible=true;    
        UsernameSignUpBox=NormalBoxColor;
        PasswordSignUpBox=NormalBoxColor;
        EmailSignUpBox=NormalBoxColor;
    }

    partial void OnUsernameSignUpChanged(string value)
    {
        if(string.IsNullOrWhiteSpace(value))
        {
            UsernameSignUpBox= ErrorBoxColor;
            UsernameSignUpMessage = "Username is required.";

            return;
        }
        if(value.Length <= 4)
        {
            UsernameSignUpBox = ErrorBoxColor;
            UsernameSignUpMessage = "must be at least 4 characters.";
            return;
        }

        UsernameSignUpBox=NormalBoxColor;
        UsernameSignUpMessage = "";
    }
    partial void OnPasswordSignUpChanged(string value)
    {
        if(string.IsNullOrWhiteSpace(value))
        {
            PasswordSignUpBox= ErrorBoxColor;
            PasswordSignUpMessage = "Username is required.";

            return;
        }
        if(value.Length <= 4)
        {
            PasswordSignUpBox = ErrorBoxColor;
            PasswordSignUpMessage = "must be at least 4 characters.";
            return;
        }
        PasswordSignUpBox=NormalBoxColor;
        PasswordSignUpMessage="";
        
    }
    partial void OnEmailSignUpChanged(string value)
    {
        EmailSignUpBox=NormalBoxColor;
        EmailSignUpMessage="";
    }
    private async Task<bool> InputValidationsSignUpAsync()
    {
        try
        {
        bool isValid = true;
        if(UsernameSignUp.Length <= 4)
        {
            UsernameSignUpBox = ErrorBoxColor;
            UsernameSignUpMessage = "must be at least 4 characters.";
            isValid = false;

        }
        if(string.IsNullOrWhiteSpace(UsernameSignUp))
        {
            UsernameSignUpMessage = "Username is required.";
            UsernameSignUpBox = ErrorBoxColor;
            isValid = false;
        }
        if(PasswordSignUp.Length <= 4)
        {
            PasswordSignUpBox = ErrorBoxColor;
            PasswordSignUpMessage = "must be at least 4 characters.";
            isValid = false;

        }
        if(string.IsNullOrWhiteSpace(PasswordSignUp))
        {
            PasswordSignUpMessage = "Password is required.";
            PasswordSignUpBox=ErrorBoxColor;
            isValid = false;
        }
        if(!string.IsNullOrWhiteSpace(UsernameSignUp))
        {
            var accountByUsername = await _accountRepository.GetAccountByUsernameAsync(UsernameSignUp);
            if(accountByUsername != null)
            {
                UsernameSignUpBox = ErrorBoxColor;
                UsernameSignUpMessage = "Username already exists.";
                isValid = false;
            }
        }

        if(!string.IsNullOrWhiteSpace(EmailSignUp))
        {
            var accountByEmail = await _accountRepository.GetAccountByEmailAsync(EmailSignUp);
            if(accountByEmail != null)
            {
                EmailSignUpBox= ErrorBoxColor;
                EmailSignUpMessage="Email already used.";
                isValid = false;
            }
        }

        return isValid;        
        }
        catch (Exception e)
        {
            return false;
        }

    }
    // SIGN UP
    [RelayCommand]
    private async Task SignUpAsync()
    {
        if (IsBusy)
        {
            return;
        }
            System.Diagnostics.Debug.WriteLine("-----------------------------------");
            System.Diagnostics.Debug.WriteLine("Validating...");
            System.Diagnostics.Debug.WriteLine("-----------------------------------");
            bool isValid = await InputValidationsSignUpAsync();
            System.Diagnostics.Debug.WriteLine("-----------------------------------");
            System.Diagnostics.Debug.WriteLine("Done...");
            System.Diagnostics.Debug.WriteLine("-----------------------------------");
            if(!isValid)
            {
                return;
            }
        try
        {


            IsBusy = true;
        
            var popup= new SignUpProcessingPopup(this); 
            Shell.Current.ShowPopup(popup);

            AccountModel newAccount = new AccountModel
            {
                Username =  UsernameSignUp,
                Password = PasswordSignUp,
                Email = EmailSignUp,
                CreatedAt = DateTime.UtcNow
            };
            var account = await _authenticationService.SignUpAsync(newAccount);
            if (account == null)
            {
                Message = "Sign up failed. Please try again.";
                return;
            }
            IsSignedUp=true;

            Message = "Sign up Successful you can now log in.";
            UsernameSignUp = string.Empty;
            EmailSignUp=string.Empty;
            PasswordSignUp=string.Empty;
            UsernameSignUpMessage=string.Empty;
            EmailSignUpMessage=string.Empty;
            PasswordSignUpMessage=string.Empty;


        }
        catch (Exception ex)
        {
            Message = $"Error: {ex.Message}";
            System.Diagnostics.Debug.WriteLine("-----------------------------------");
            System.Diagnostics.Debug.WriteLine($"Message: {ex.Message}");
            System.Diagnostics.Debug.WriteLine("-----------------------------------");
            IsSignedUp = false;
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

            if (string.IsNullOrWhiteSpace(EmailLogin) || string.IsNullOrWhiteSpace(PasswordLogin))
            {
                await MauiAlerts.Toast.Make("Please enter your email and password.").Show();
                return;
            }

            var account = await _authenticationService.LoginAsync(
                EmailLogin,
                PasswordLogin
            );

            if (account == null)
            {
                await MauiAlerts.Toast.Make("Invalid email or password.").Show();
                return;
            }

            CurrentAccount = account;
            UserSession.CurrentAccount = account;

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
        UserSession.CurrentAccount = null;

        EmailLogin = string.Empty;
        PasswordLogin = string.Empty;

        await Task.CompletedTask;
    }
}
