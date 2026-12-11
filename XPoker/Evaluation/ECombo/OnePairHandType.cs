using XPoker.Enums;
using XPoker.Models;

namespace XPoker.Evaluation.ECombo
{
    public sealed class OnePairHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.OnePair;
        public override string Name => "One Pair";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            return FindHighestGroupRank(cards, 2).HasValue;
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            Rank? pairRank = FindHighestGroupRank(cards, 2);
            return pairRank.HasValue ? IndicesOfRanks(cards, pairRank.Value) : new List<int>();
        }
    }
}
