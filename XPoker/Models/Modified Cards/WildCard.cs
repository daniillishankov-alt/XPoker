using XPoker.Enums;

namespace XPoker.Models.Modified_Cards
{
    // Wild card has the unique Wild suit and matches every suit when evaluating flushes
    public sealed class WildCard(Rank rank) : Card(Suit.Wild, rank)
    {
        public override bool IsMatch(ICard other) => true;

        public override Score GetScore()
        {
            return new Score(GetChipValue(), 1);
        }
    }
}
