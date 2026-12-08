using System.Security;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SWT_project_advance_mobapp.Views;
namespace ViewModels;

public partial class ForgotPasswordViewModel : ObservableObject
{

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private int resendCountdown ;
    [ObservableProperty]
    private bool resendCountDownIsVisible;

    [ObservableProperty]
    private bool resendCodeButtonIsVisible;
    public ForgotPasswordViewModel()
    {
        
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
    [RelayCommand]
    private async Task RequestCodeAsync()
    {
        //
        //-- request code here
        //
        
        _=StartCountDownAsync();
    }

    [RelayCommand]
    private async Task SubmitEmailAsync()
    {   
        await RequestCodeAsync();
        await Shell.Current.GoToAsync(nameof(EmailVerificationPage));
    }
    
}