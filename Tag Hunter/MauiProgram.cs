using Microsoft.Extensions.Logging;
using Tag_Hunter.Services;
using Tag_Hunter.ViewModels;
using Tag_Hunter.Pages;
using Tag_Hunter.Models;

namespace Tag_Hunter
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .Services
                    .AddSingleton<MainPage>()
                    .AddSingleton<TripManager>()
                    .AddSingleton<MainPageViewModel>()
                    .AddSingleton<AppSettings>()
                    .AddSingleton<SettingsPageViewModel>()
                    .AddSingleton<SettingsPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
