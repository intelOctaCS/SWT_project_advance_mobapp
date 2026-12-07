using SWT_project_advance_mobapp.Views;
using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific;
namespace SWT_project_advance_mobapp
{
    public partial class App : Microsoft.Maui.Controls.Application
    {
        public App()
        {
            InitializeComponent();
    Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.Application
        .SetWindowSoftInputModeAdjust(
            this,
            WindowSoftInputModeAdjust.Resize
        );
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}