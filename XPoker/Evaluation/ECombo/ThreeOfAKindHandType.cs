using XPoker.Enums;
using XPoker.Models;

namespace XPoker.Evaluation.ECombo
{
    public sealed class ThreeOfAKindHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.ThreeOfAKind;
        public override string Name => "Three of a Kind";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            return FindHighestGroupRank(cards, 3).HasValue;
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            Rank? tripsRank = FindHighestGroupRank(cards, 3);
            return tripsRank.HasValue ? IndicesOfRanks(cards, tripsRank.Value) : new List<int>();
        }
    }
}
