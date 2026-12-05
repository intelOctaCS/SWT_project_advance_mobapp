using SWT_project_advance_mobapp.Views;
namespace SWT_project_advance_mobapp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AuthenticationPage());
        }
    }
}