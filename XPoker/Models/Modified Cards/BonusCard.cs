using XPoker.Enums;

namespace XPoker.Models.Modified_Cards
{
    // Bonus card grants +10 extra points over the base card value when scored
    public sealed class BonusCard(Suit suit, Rank rank) : Card(suit, rank)
    {
        public const int BonusPoints = 10;

        public override int GetChipValue()
        {
            return base.GetChipValue() + BonusPoints;
        }

        public override Score GetScore()
        {
            return new Score(GetChipValue(), 1);
        }
    }
}
