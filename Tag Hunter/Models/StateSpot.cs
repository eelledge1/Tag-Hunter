using CommunityToolkit.Mvvm.ComponentModel;

namespace Tag_Hunter.Models
{
    public partial class StateSpot : ObservableObject
    {
        [ObservableProperty]
        private string stateName = string.Empty;

        [ObservableProperty]
        private int timesSeen;

        [ObservableProperty]
        private int totalPoints;

        public bool IsFirstTime => TimesSeen == 1;
    }
}
