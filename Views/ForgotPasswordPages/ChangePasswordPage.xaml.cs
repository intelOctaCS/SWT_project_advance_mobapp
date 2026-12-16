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
}
