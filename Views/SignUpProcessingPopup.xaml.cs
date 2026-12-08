
using CommunityToolkit.Maui.Views;
using ViewModels;
using System.ComponentModel;
namespace SWT_project_advance_mobapp.Views;

public partial class SignUpProcessingPopup : Popup
{
	public SignUpProcessingPopup(AuthenticationViewModel vm)
	{
		InitializeComponent();
		BindingContext= vm;

		vm.PropertyChanged += OnViewModelPropertyChanged;

	}
	private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == nameof(AuthenticationViewModel.IsBusy))
		{
			bool isBusy = ((AuthenticationViewModel)sender!).IsBusy;
			if(isBusy)
			{
				ProcessingMessage.IsVisible=true;
				SuccessfulMessage.IsVisible=false;
			}else
			{
				ProcessingMessage.IsVisible=false;
				SuccessfulMessage.IsVisible=true;
				
			}
		}
		
	}
	private async void OnContinueClicked(object sender, EventArgs e)
	{

		await CloseAsync();
	}
}