namespace SWT_project_advance_mobapp.Views;

public partial class EmailVerificationPage : ContentPage
{
	public EmailVerificationPage()
	{
		InitializeComponent();
		BindingContext = Application.Current!
			.Handler!
			.MauiContext!
			.Services
			.GetRequiredService<ViewModels.ForgotPasswordViewModel>();
	}
}