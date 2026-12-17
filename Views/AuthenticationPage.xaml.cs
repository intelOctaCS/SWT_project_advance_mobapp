namespace SWT_project_advance_mobapp.Views;

public partial class AuthenticationPage : ContentPage
{
	public AuthenticationPage()
	{
		InitializeComponent();
		BindingContext = new ViewModels.AuthenticationViewModel();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		// Always land on Sign in when we come back from logout or password reset.
		if (BindingContext is ViewModels.AuthenticationViewModel viewModel)
		{
			viewModel.ShowLoginCommand.Execute(null);
		}
	}

	private void OnEyeTapped(object sender, TappedEventArgs e)
	{
		// Show the password and a normal eye, or hide it and show the slashed eye.
		PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
		EyeImage.Source = PasswordEntry.IsPassword ? "eye_slash.svg" : "eye_show.svg";
	}

	private void OnEyeSignUpTapped(object sender, TappedEventArgs e)
	{
		PasswordSignUpEntry.IsPassword = !PasswordSignUpEntry.IsPassword;
		EyeSignUpImage.Source = PasswordSignUpEntry.IsPassword ? "eye_slash.svg" : "eye_show.svg";
	}

	private async void OnForgotPasswordTapped(object sender, TappedEventArgs e)
	{
		await Shell.Current.GoToAsync("ForgotPasswordPage");
	}
}
