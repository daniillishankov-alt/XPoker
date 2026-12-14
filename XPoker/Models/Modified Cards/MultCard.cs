using XPoker.Enums;

namespace XPoker.Models.Modified_Cards
{
    // Multiplier card adds the multiplier (+1) when scored
    public sealed class MultCard(Suit suit, Rank rank) : Card(suit, rank)
    {
        public const int MultiplierFactor = 2;

        public override Score GetScore()
        {
            return new Score(GetChipValue(), MultiplierFactor);
        }
    }
}
