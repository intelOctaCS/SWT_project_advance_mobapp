using CommunityToolkit.Maui.Views;
using ViewModels;
namespace SWT_project_advance_mobapp.Views;

public partial class ProcessingPopup : Popup
{
    private readonly ForgotPasswordViewModel _viewModel;
    public ProcessingPopup(ForgotPasswordViewModel vm)
    {
        InitializeComponent();
        _viewModel = vm;
        BindingContext = vm;
    }

    private async void OnButtonClicked(object sender, EventArgs e)
    {
        await CloseAsync();
        await _viewModel.ContinueAsync();
    }
}
