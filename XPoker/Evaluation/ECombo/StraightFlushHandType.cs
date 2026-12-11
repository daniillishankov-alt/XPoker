using XPoker.Enums;
using XPoker.Models;

namespace XPoker.Evaluation.ECombo
{
    public sealed class StraightFlushHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.StraightFlush;
        public override string Name => "Straight Flush";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            return HasFiveCardFlush(cards) &&
                   TryGetStraightHighRank(cards, out int highRank) &&
                   highRank != 14;
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards) => AllIndicesIfMatch(cards);
    }
}
