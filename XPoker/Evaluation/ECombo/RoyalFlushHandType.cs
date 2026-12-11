using XPoker.Enums;
using XPoker.Models;

namespace XPoker.Evaluation.ECombo
{
    public sealed class RoyalFlushHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.RoyalFlush;
        public override string Name => "Royal flush";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            return HasFiveCardFlush(cards) &&
                   TryGetStraightHighRank(cards, out int highRank) &&
                   highRank == 14;
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards) => AllIndicesIfMatch(cards);
    }
}
