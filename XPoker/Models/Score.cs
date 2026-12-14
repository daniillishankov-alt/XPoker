using XPoker.Enums;

namespace XPoker.Models
{
    // Combines Points (chips) and Multiplier returned when a card scores
    public sealed class Score(int points, int multiplier = 1)
    {
        public int Points { get; set; } = points;
        public int Multiplier { get; set; } = multiplier;

        // Factor applied to the whole combination's total multiplier (1 = no effect)
        public int ComboMultiplierFactor { get; set; } = 1;
    }
}
