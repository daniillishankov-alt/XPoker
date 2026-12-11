using XPoker.Enums;

namespace XPoker.Models
{
    // Combines Points (chips) and Multiplier returned when a card scores
    public sealed class Score
    {
        public int Points { get; set; }
        public int Multiplier { get; set; }

        public Score(int points, int multiplier = 1)
        {
            Points = points;
            Multiplier = multiplier;
        }
    }
}
