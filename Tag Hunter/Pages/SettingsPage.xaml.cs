using CommunityToolkit.Mvvm.Input;
using Tag_Hunter.ViewModels;

namespace Tag_Hunter.Pages;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
