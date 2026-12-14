using XPoker.Enums;

namespace XPoker.Models.Modified_Cards
{
    // Wild card counts as every suit when evaluating flushes
    public sealed class WildCard(Suit suit, Rank rank) : Card(suit, rank)
    {

        public override Score GetScore()
        {
            return new Score(GetChipValue(), 1);
        }
    }
}
