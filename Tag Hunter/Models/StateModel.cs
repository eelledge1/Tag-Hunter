using CommunityToolkit.Mvvm.ComponentModel;

namespace Tag_Hunter.Models
{
    public partial class StateModel : ObservableObject
    {
        [ObservableProperty]
        private string stateName;

        [ObservableProperty]
        private int timesSeen;
    }
}
