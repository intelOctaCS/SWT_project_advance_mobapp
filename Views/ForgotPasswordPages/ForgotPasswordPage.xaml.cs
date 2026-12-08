namespace SWT_project_advance_mobapp.Views;
public partial class ForgotPasswordPage : ContentPage
{	
	public ForgotPasswordPage()
	{
		InitializeComponent();
		BindingContext = Application.Current!
        .Handler!
        .MauiContext!
        .Services
        .GetRequiredService<ViewModels.ForgotPasswordViewModel>();
	}
}