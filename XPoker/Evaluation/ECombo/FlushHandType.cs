using XPoker.Enums;
using XPoker.Models;

namespace XPoker.Evaluation.ECombo
{
    public sealed class FlushHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.Flush;
        public override string Name => "Flush";

        public override bool IsMatch(IReadOnlyList<ICard> cards) => HasFiveCardFlush(cards);

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards) => AllIndicesIfMatch(cards);
    }
}
