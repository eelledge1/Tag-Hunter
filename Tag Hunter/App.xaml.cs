using Microsoft.Maui.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace Tag_Hunter
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            // Don’t set MainPage here!
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // MauiContext is guaranteed to be initialized here
            var mainPage = Handler.MauiContext.Services.GetService<MainPage>()
                           ?? throw new Exception("MainPage not registered with DI container.");

            return new Window(new NavigationPage(mainPage));
        }
    }
}
