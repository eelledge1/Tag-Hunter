namespace Tag_Hunter.Models
{
    public class Trip
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "My Road Trip";
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime? EndDate { get; set; }

        public List<StateSpot> SpottedStates { get; set; } = new();

        public int TotalPoints { get; set; } = 0;

        public string CurrentTargetState { get; set; } = string.Empty;
        public DateTime? TargetExpiration { get; set; }
    }
}
