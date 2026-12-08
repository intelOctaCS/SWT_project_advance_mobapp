namespace SWT_project_advance_mobapp.Views;

public partial class AuthenticationPage : ContentPage
{
	public AuthenticationPage()
	{
		InitializeComponent();
		BindingContext = new ViewModels.AuthenticationViewModel();
	}

	private void OnsignUpTapped(object sender, TappedEventArgs e)
	{
		SignUpGrid.IsVisible = true;
		LoginGrid.IsVisible = false;
	}
	private void OnLoginTapped(object sender, TappedEventArgs e)
	{
		SignUpGrid.IsVisible = false;
		LoginGrid.IsVisible = true;
	}
	private void OnEyeTapped(object sender, TappedEventArgs e)
	{
		if (PasswordEntry.IsPassword)
		{
			PasswordEntry.IsPassword = false;
			EyeImage.Source = "eye_show.svg"; 
		}
		else
		{
			PasswordEntry.IsPassword = true;
			EyeImage.Source = "eye_slash.svg"; 
		}
	}
	private async void OnForgotPasswordTapped(object sender, TappedEventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(ForgotPasswordPage));
	}
}