
using CommunityToolkit.Maui.Views;
using ViewModels;
namespace SWT_project_advance_mobapp.Views;

public partial class SignUpProcessingPopup : Popup
{
	private readonly AuthenticationViewModel _viewModel;
	public SignUpProcessingPopup(AuthenticationViewModel vm)
	{
		InitializeComponent();
		_viewModel = vm;
		BindingContext= vm;
	}
	private async void OnButtonClicked(object sender, EventArgs e)
	{
		if(_viewModel.IsSignedUp)
		{
			_viewModel.ShowLoginCommand.Execute(null);
		} 
		else
		{
			_viewModel.ShowSignUpCommand.Execute(null);
		}
		await CloseAsync();
	}
}