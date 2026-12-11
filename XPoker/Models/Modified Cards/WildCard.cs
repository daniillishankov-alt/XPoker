using XPoker.Enums;

namespace XPoker.Models.Modified_Cards
{
    // Wild card counts as every suit when evaluating flushes
    public sealed class WildCard : Card
    {
        public WildCard(Suit suit, Rank rank) : base(suit, rank)
        {
        }

        public override bool IsWild => true;
    }
}
