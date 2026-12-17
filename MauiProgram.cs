using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;

namespace SWT_project_advance_mobapp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddSingleton<ViewModels.ForgotPasswordViewModel>();


            #if ANDROID
            EntryHandler.Mapper.AppendToMapping("RemoveUnderline", (handler, view) =>
            {
                handler.PlatformView.Background = null;
            });
            #endif
            #if DEBUG
                        builder.Logging.AddDebug();
            #endif

                        return builder.Build();
        }
    }
}
