using Tag_Hunter.Pages;
using Tag_Hunter.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Tag_Hunter;

public partial class MainPage : ContentPage
{
    public MainPage(MainPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        // Correct way to resolve a view model via DI in MAUI
        var vm = Application.Current.Handler.MauiContext.Services.GetService<SettingsPageViewModel>();

        // Create the settings page with the resolved VM
        var settingsPage = new SettingsPage(vm);

        // Navigate to the page
        await Navigation.PushAsync(settingsPage);
    }
}
