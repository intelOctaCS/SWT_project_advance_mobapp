namespace SWT_project_advance_mobapp.Views;

public partial class ChangePasswordPage : ContentPage
{
	public ChangePasswordPage()
	{
		InitializeComponent();
		BindingContext = Application.Current!
			.Handler!
			.MauiContext!
			.Services
			.GetRequiredService<ViewModels.ForgotPasswordViewModel>();
	}

	private void OnNewPasswordEyeTapped(object sender, TappedEventArgs e)
	{
		NewPasswordEntry.IsPassword = !NewPasswordEntry.IsPassword;
		NewPasswordEyeImage.Source = NewPasswordEntry.IsPassword ? "eye_slash.svg" : "eye_show.svg";
	}

	private void OnConfirmPasswordEyeTapped(object sender, TappedEventArgs e)
	{
		ConfirmNewPasswordEntry.IsPassword = !ConfirmNewPasswordEntry.IsPassword;
		ConfirmPasswordEyeImage.Source = ConfirmNewPasswordEntry.IsPassword ? "eye_slash.svg" : "eye_show.svg";
	}
}
