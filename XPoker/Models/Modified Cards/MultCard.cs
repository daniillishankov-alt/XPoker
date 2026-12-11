using XPoker.Enums;

namespace XPoker.Models.Modified_Cards
{
    // Multiplier card adds the multiplier (+1) when scored
    public sealed class MultCard : Card
    {
        public const int MultiplierFactor = 2;

        public MultCard(Suit suit, Rank rank) : base(suit, rank)
        {
        }

        public override Score GetScore()
        {
            return new Score(GetChipValue(), MultiplierFactor);
        }
    }
}
