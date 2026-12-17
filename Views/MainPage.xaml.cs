using Services;

namespace SWT_project_advance_mobapp.Views
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            var username = UserSession.Username;
            HomeTitleLabel.Text = string.IsNullOrWhiteSpace(username) ? "Home" : username;
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            UserSession.CurrentAccount = null;
            await Shell.Current.GoToAsync("//AuthenticationPage");
        }


    }
}
