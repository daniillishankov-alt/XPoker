using XPoker.Enums;
using XPoker.Models;

namespace XPoker.Evaluation.ECombo
{
    public sealed class StraightHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.Straight;
        public override string Name => "Straight";

        public override bool IsMatch(IReadOnlyList<ICard> cards) => TryGetStraightHighRank(cards, out _);

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards) => AllIndicesIfMatch(cards);
    }
}
