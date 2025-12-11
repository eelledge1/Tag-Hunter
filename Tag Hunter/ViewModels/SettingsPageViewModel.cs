using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tag_Hunter.Models;
using Tag_Hunter.Services;

namespace Tag_Hunter.ViewModels
{
    public partial class SettingsPageViewModel : ObservableObject
    {
        private readonly AppSettings _settings;
        private readonly TripManager _tripManager;

        [ObservableProperty]
        private bool removeAds;

        public SettingsPageViewModel(AppSettings settings, TripManager tripManager)
        {
            _settings = settings;
            _tripManager = tripManager;

            RemoveAds = settings.RemoveAds;
        }

        partial void OnRemoveAdsChanged(bool value)
        {
            _settings.RemoveAds = value;
            // In a real app, you’d save to disk here
        }

        [RelayCommand]
        private void ResetTrip()
        {
            _tripManager.StartNewTrip("New Road Trip");
        }

        [RelayCommand]
        public async Task StartNewTrip()
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Confirm",
                "Start a new trip? This will reset all progress.",
                "Yes",
                "No");

            if (!confirm)
                return;

            _tripManager.StartNewTrip("My Road Trip");
            _tripManager.SaveTrip();

            await Application.Current.MainPage.Navigation.PopToRootAsync();
        }

    }
}
