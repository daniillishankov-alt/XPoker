using XPoker.Enums;

namespace XPoker.Models.Modified_Cards
{
    // Glass card has a chance 1/5 to double the multiplier of the combination when scored
    internal class GlassCard(Suit suit, Rank rank) : Card(suit, rank)
    {
        public const int TriggerChanceDenominator = 5;
        public const int ComboMultiplierFactor = 2;

        public override Score GetScore()
        {
            bool triggered = Random.Shared.Next(TriggerChanceDenominator) == 0;
            return new Score(GetChipValue(), 1)
            {
                ComboMultiplierFactor = triggered ? GlassCard.ComboMultiplierFactor : 1
            };
        }
    }
}
