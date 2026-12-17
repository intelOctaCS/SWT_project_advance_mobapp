using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Services;
using SWT_project_advance_mobapp.Views;
using CommunityToolkit.Maui.Extensions;
using MauiAlerts = CommunityToolkit.Maui.Alerts;
namespace ViewModels;

public partial class ForgotPasswordViewModel : ObservableObject
{
    private readonly PasswordResetService _passwordResetService;
    private string _sentCode = string.Empty;
    private string _pendingRoute = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string verificationCode = string.Empty;

    [ObservableProperty]
    private string newPassword = string.Empty;

    [ObservableProperty]
    private string confirmNewPassword = string.Empty;

    [ObservableProperty]
    private int resendCountdown ;
    [ObservableProperty]
    private bool resendCountDownIsVisible;

    [ObservableProperty]
    private bool resendCodeButtonIsVisible;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string message = string.Empty;

    public ForgotPasswordViewModel()
    {
        _passwordResetService = new PasswordResetService();
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task GoToLoginAsync()
    {
        await Shell.Current.GoToAsync("//AuthenticationPage");
    }

    private void ShowProcessingPopup()
    {
        Message = string.Empty;
        _pendingRoute = string.Empty;
        var popup = new ProcessingPopup(this);
        Shell.Current.ShowPopup(popup);
    }

    public async Task ContinueAsync()
    {
        var route = _pendingRoute;
        _pendingRoute = string.Empty;
        if (!string.IsNullOrEmpty(route))
        {
            await Shell.Current.GoToAsync(route);
        }
    }

    private async Task StartCountDownAsync()
    {   
        ResendCodeButtonIsVisible=false;
        ResendCountDownIsVisible=true;
        ResendCountdown = 10;

        while (ResendCountdown > 0)
        {
            await Task.Delay(1000);
            ResendCountdown--;
        }
        ResendCodeButtonIsVisible=true;
        ResendCountDownIsVisible=false;
    }

    private async Task<bool> RequestCodeInternalAsync()
    {
        if (string.IsNullOrWhiteSpace(Email))
        {
            Message = "Please enter your email.";
            await MauiAlerts.Toast.Make(Message).Show();
            return false;
        }

        try
        {
            // 5-digit code, as shown on the Forgot Password screen.
            var code = Random.Shared.Next(10000, 100000).ToString();
            var sent = await _passwordResetService.SendVerificationCodeAsync(Email.Trim(), code);
            if (!sent)
            {
                Message = "No account found with that email.";
                await MauiAlerts.Toast.Make(Message).Show();
                return false;
            }

            _sentCode = code;
            _ = StartCountDownAsync();
            Message = $"Verification code sent to {Email.Trim()}.";
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Request code failed: {ex.Message}");
            Message = ex is SmtpEmailException ? ex.Message : "Failed to send the code. Please try again.";
            await MauiAlerts.Toast.Make(Message).Show();
            return false;
        }
    }

    [RelayCommand]
    private async Task RequestCodeAsync()
    {
        if (IsBusy)
        {
            return;
        }

        ShowProcessingPopup();
        try
        {
            IsBusy = true;
            if (await RequestCodeInternalAsync())
            {
                await MauiAlerts.Toast.Make("A new verification code was sent.").Show();
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SubmitEmailAsync()
    {
        if (IsBusy)
        {
            return;
        }

        ShowProcessingPopup();
        try
        {
            IsBusy = true;
            if (await RequestCodeInternalAsync())
            {
                _pendingRoute = nameof(EmailVerificationPage);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task VerifyCodeAsync()
    {
        if (string.IsNullOrWhiteSpace(VerificationCode))
        {
            await MauiAlerts.Toast.Make("Please enter the verification code.").Show();
            return;
        }

        if (VerificationCode.Trim() != _sentCode)
        {
            await MauiAlerts.Toast.Make("Invalid verification code.").Show();
            return;
        }

        VerificationCode = string.Empty;
        await MauiAlerts.Toast.Make("Email verified successfully.").Show();
        await Shell.Current.GoToAsync(nameof(ChangePasswordPage));
    }

    [RelayCommand]
    private async Task ChangePasswordAsync()
    {
        if (IsBusy)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(NewPassword) || NewPassword.Length < 4)
        {
            await MauiAlerts.Toast.Make("Password must be at least 4 characters.").Show();
            return;
        }

        if (NewPassword != ConfirmNewPassword)
        {
            await MauiAlerts.Toast.Make("Passwords do not match.").Show();
            return;
        }

        ShowProcessingPopup();
        try
        {
            IsBusy = true;
            Message = "Changing your password...";

            var changed = await _passwordResetService.ChangePasswordAsync(Email.Trim(), NewPassword);
            if (!changed)
            {
                Message = "No account found with that email.";
                await MauiAlerts.Toast.Make(Message).Show();
                return;
            }

            Email = string.Empty;
            _sentCode = string.Empty;
            NewPassword = string.Empty;
            ConfirmNewPassword = string.Empty;

            _pendingRoute = "//AuthenticationPage";
            Message = "Password changed successfully. You can now log in.";
            await MauiAlerts.Toast.Make("Password changed successfully.").Show();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Change password failed: {ex.Message}");
            Message = "Failed to change the password. Please try again.";
            await MauiAlerts.Toast.Make(Message).Show();
        }
        finally
        {
            IsBusy = false;
        }
    }
    
}
