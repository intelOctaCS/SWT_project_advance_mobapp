using SWT_project_advance_mobapp.Views;
namespace SWT_project_advance_mobapp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Absolute routes used by the auth flow.
            Routing.RegisterRoute(nameof(WelcomePage), typeof(WelcomePage));
            Routing.RegisterRoute(nameof(AuthenticationPage), typeof(AuthenticationPage));
            Routing.RegisterRoute(nameof(ForgotPasswordPage), typeof(ForgotPasswordPage));
            Routing.RegisterRoute(nameof(EmailVerificationPage), typeof(EmailVerificationPage));
            Routing.RegisterRoute(nameof(ChangePasswordPage), typeof(ChangePasswordPage));
        }
        
    }
}
