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
}