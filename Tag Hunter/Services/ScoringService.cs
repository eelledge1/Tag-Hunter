using Tag_Hunter.Models;

namespace Tag_Hunter .Services
{
    public static class ScoringService
    {
        public static int CalculatePoints(StateSpot spot, string currentTarget)
        {
            int basePoints = spot.StateName.Replace(" ", "").Length;
            int firstTimeBonus = spot.IsFirstTime ? 10 : 0;
            int targetBonus = (spot.StateName == currentTarget) ? 50 : 0;

            return basePoints + firstTimeBonus + targetBonus;
        }
    }
}
