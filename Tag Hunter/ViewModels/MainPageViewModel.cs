using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Tag_Hunter.Models;
using Tag_Hunter.Services;

namespace Tag_Hunter.ViewModels
{
    public partial class MainPageViewModel : ObservableObject
    {
        private readonly TripManager _tripManager;
        private readonly System.Timers.Timer _timer;

        [ObservableProperty]
        private string targetPlate = "";

        [ObservableProperty]
        private string countdown = "";

        [ObservableProperty]
        private int totalPoints;

        public ObservableCollection<StateSpot> States { get; } = new();

        public MainPageViewModel(TripManager tripManager)
        {
            _tripManager = tripManager;

            _tripManager.TripReset += OnTripReset;

            Application.Current.Dispatcher.Dispatch(() =>
            {
                LoadTrip();
            });

            TargetPlate = _tripManager.CurrentTrip.CurrentTargetState;
            Countdown = $"{_tripManager.GetTimeRemaining().Minutes:D2}:{_tripManager.GetTimeRemaining().Seconds:D2}";


            _timer = new System.Timers.Timer(1000);
            _timer.Elapsed += (s, e) => UpdateCountdown();
            _timer.Start();
        }

        private void LoadTrip()
        {
            States.Clear();

            // Get AllStates from TripManager
            var allStatesField = _tripManager
                .GetType()
                .GetField("AllStates", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var allStates = allStatesField?.GetValue(_tripManager) as List<string>;

            if (allStates == null)
                return;

            foreach (var stateName in allStates)
            {
                var spot = _tripManager.CurrentTrip.SpottedStates.FirstOrDefault(s => s.StateName == stateName);
                if (spot == null)
                {
                    spot = new StateSpot { StateName = stateName };
                }
                States.Add(spot);
            }

            TargetPlate = _tripManager.CurrentTrip.CurrentTargetState;
            TotalPoints = _tripManager.CurrentTrip.TotalPoints;
            UpdateCountdown();
        }

        private void UpdateCountdown()
        {
            var remaining = _tripManager.GetTimeRemaining();

            if (remaining <= TimeSpan.Zero)
            {
                // If timer expired but target wasn't found, select a new target
                _tripManager.SetNewTargetPlate();
                TargetPlate = _tripManager.CurrentTrip.CurrentTargetState;
                Countdown = "15:00"; // or reset from GetTimeRemaining if needed
            }
            else
            {
                Countdown = $"{remaining.Minutes:D2}:{remaining.Seconds:D2}";
            }
        }

        [RelayCommand]
        private void MarkState(StateSpot spot)
        {
            spot.TimesSeen++;
            spot.TotalPoints += spot.StateName.Length + (spot.TimesSeen == 1 ? 10 : 0);

            // Update shared trip data
            _tripManager.MarkStateAsSeen(spot.StateName);

            // Update global view model properties
            TotalPoints = _tripManager.CurrentTrip.TotalPoints;
            TargetPlate = _tripManager.CurrentTrip.CurrentTargetState;
        }

        private void OnTripReset()
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                LoadTrip(); // Reload all data
            });
        }
    }
}
