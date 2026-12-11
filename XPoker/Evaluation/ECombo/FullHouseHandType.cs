using XPoker.Enums;
using XPoker.Models;

namespace XPoker.Evaluation.ECombo
{
    public sealed class FullHouseHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.FullHouse;
        public override string Name => "Full House";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            List<int> counts = cards.GroupBy(c => c.Rank).Select(g => g.Count()).ToList();
            return counts.Any(count => count >= 3) && counts.Count(count => count >= 2) >= 2;
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            if (!IsMatch(cards))
            {
                return new List<int>();
            }

            Rank tripsRank = FindHighestGroupRank(cards, 3)!.Value;
            Rank pairRank = FindHighestGroupRank(cards, 2, tripsRank)!.Value;

            return IndicesOfRanks(cards, tripsRank, pairRank);
        }
    }
}
