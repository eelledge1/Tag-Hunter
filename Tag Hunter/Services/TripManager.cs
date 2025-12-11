using Tag_Hunter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Tag_Hunter.Services;
using Microsoft.Maui.Storage;
using System.Text.Json;

namespace Tag_Hunter.Services
{
    public class TripManager
    {
        private const string TripDataKey = "SavedTrip";
        public Trip CurrentTrip { get; private set; }

        public event Action? TripReset;

        private readonly List<string> AllStates = new()
        {
            "Alabama","Alaska","Arizona","Arkansas","California","Colorado","Connecticut",
            "Delaware","Florida","Georgia","Hawaii","Idaho","Illinois","Indiana","Iowa",
            "Kansas","Kentucky","Louisiana","Maine","Maryland","Massachusetts","Michigan",
            "Minnesota","Mississippi","Missouri","Montana","Nebraska","Nevada","New Hampshire",
            "New Jersey","New Mexico","New York","North Carolina","North Dakota","Ohio",
            "Oklahoma","Oregon","Pennsylvania","Rhode Island","South Carolina","South Dakota",
            "Tennessee","Texas","Utah","Vermont","Virginia","Washington","West Virginia",
            "Wisconsin","Wyoming"
        };

        public TripManager()
        {
            LoadTrip();
        }

        public void StartNewTrip(string name)
        {
            CurrentTrip = new Trip
            {
                Name = name,
                StartDate = DateTime.UtcNow,
                SpottedStates = new List<StateSpot>(),
                TotalPoints = 0
            };

            SetNewTargetPlate();

            TripReset?.Invoke();
        }

        public void MarkStateAsSeen(string stateName)
        {
            var spot = CurrentTrip.SpottedStates.FirstOrDefault(s => s.StateName == stateName);
            if (spot == null)
            {
                spot = new StateSpot { StateName = stateName, TimesSeen = 0, TotalPoints = 0 };
                CurrentTrip.SpottedStates.Add(spot);
            }

            spot.TimesSeen += 1;

            int pointsEarned = ScoringService.CalculatePoints(spot, CurrentTrip.CurrentTargetState);
            spot.TotalPoints += pointsEarned;
            CurrentTrip.TotalPoints += pointsEarned;

            // Check for target match
            if (stateName == CurrentTrip.CurrentTargetState && CurrentTrip.TargetExpiration.HasValue && DateTime.UtcNow <= CurrentTrip.TargetExpiration.Value)
            {
                // Found it in time! Choose new target
                SetNewTargetPlate();
            }
            SaveTrip();
        }

        public void SetNewTargetPlate()
        {
            var random = new Random();
            CurrentTrip.CurrentTargetState = AllStates[random.Next(AllStates.Count)];
            CurrentTrip.TargetExpiration = DateTime.UtcNow.AddMinutes(15);
        }

        public TimeSpan GetTimeRemaining()
        {
            if (CurrentTrip.TargetExpiration.HasValue)
            {
                return CurrentTrip.TargetExpiration.Value - DateTime.UtcNow;
            }
            return TimeSpan.Zero;
        }

        public void SaveTrip()
        {
            var json = JsonSerializer.Serialize(CurrentTrip);
            Preferences.Set(TripDataKey, json);
        }

        public void LoadTrip()
        {
            if (Preferences.ContainsKey(TripDataKey))
            {
                var json = Preferences.Get(TripDataKey, string.Empty);
                if (!string.IsNullOrEmpty(json))
                {
                    try
                    {
                        CurrentTrip = JsonSerializer.Deserialize<Trip>(json);
                        return;
                    }
                    catch
                    {
                        // fallback to new trip if deserialization fails
                    }
                }
            }

            StartNewTrip("My Road Trip");
        }
    }
}
