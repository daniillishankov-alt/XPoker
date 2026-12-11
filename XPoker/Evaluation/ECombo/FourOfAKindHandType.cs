using XPoker.Enums;
using XPoker.Models;

namespace XPoker.Evaluation.ECombo
{
    public sealed class FourOfAKindHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.FourOfAKind;
        public override string Name => "Four of a Kind";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            return FindHighestGroupRank(cards, 4).HasValue;
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            Rank? quadRank = FindHighestGroupRank(cards, 4);
            return quadRank.HasValue ? IndicesOfRanks(cards, quadRank.Value) : new List<int>();
        }
    }
}
