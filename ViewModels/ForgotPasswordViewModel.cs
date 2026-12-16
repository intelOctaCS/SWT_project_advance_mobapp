using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Services;
using SWT_project_advance_mobapp.Views;
using MauiAlerts = CommunityToolkit.Maui.Alerts;
namespace ViewModels;

public partial class ForgotPasswordViewModel : ObservableObject
{
    private readonly ChangePasswordService _changePasswordService;
    private string _sentCode = string.Empty;
    private bool _isBusy;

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
    public ForgotPasswordViewModel()
    {
        _changePasswordService = new ChangePasswordService();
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
            await MauiAlerts.Toast.Make("Please enter your email.").Show();
            return false;
        }

        try
        {
            var code = Random.Shared.Next(100000, 1000000).ToString();
            var sent = await _changePasswordService.SendVerificationCodeAsync(Email.Trim(), code);
            if (!sent)
            {
                await MauiAlerts.Toast.Make("No account found with that email.").Show();
                return false;
            }

            _sentCode = code;
            _ = StartCountDownAsync();
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Request code failed: {ex.Message}");
            await MauiAlerts.Toast.Make("Failed to send the code. Please try again.").Show();
            return false;
        }
    }

    [RelayCommand]
    private async Task RequestCodeAsync()
    {
        if (_isBusy)
        {
            return;
        }

        try
        {
            _isBusy = true;
            await RequestCodeInternalAsync();
        }
        finally
        {
            _isBusy = false;
        }
    }

    [RelayCommand]
    private async Task SubmitEmailAsync()
    {
        if (_isBusy)
        {
            return;
        }

        try
        {
            _isBusy = true;
            if (!await RequestCodeInternalAsync())
            {
                return;
            }

            await Shell.Current.GoToAsync(nameof(EmailVerificationPage));
        }
        finally
        {
            _isBusy = false;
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
        await Shell.Current.GoToAsync(nameof(ChangePasswordPage));
    }

    [RelayCommand]
    private async Task ChangePasswordAsync()
    {
        if (_isBusy)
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

        try
        {
            _isBusy = true;

            var changed = await _changePasswordService.ChangePasswordAsync(Email.Trim(), NewPassword);
            if (!changed)
            {
                await MauiAlerts.Toast.Make("No account found with that email.").Show();
                return;
            }

            Email = string.Empty;
            _sentCode = string.Empty;
            NewPassword = string.Empty;
            ConfirmNewPassword = string.Empty;

            await MauiAlerts.Toast.Make("Password changed successfully.").Show();
            await Shell.Current.GoToAsync("//AuthenticationPage");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Change password failed: {ex.Message}");
            await MauiAlerts.Toast.Make("Failed to change the password. Please try again.").Show();
        }
        finally
        {
            _isBusy = false;
        }
    }
    
}
