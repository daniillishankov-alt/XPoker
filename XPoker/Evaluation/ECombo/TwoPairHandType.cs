using XPoker.Enums;
using XPoker.Models;

namespace XPoker.Evaluation.ECombo
{
    public sealed class TwoPairHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.TwoPair;
        public override string Name => "Two Pair";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            return cards.GroupBy(c => c.Rank).Count(g => g.Count() >= 2) >= 2;
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            Rank[] pairRanks = cards
                .GroupBy(c => c.Rank)
                .Where(g => g.Count() >= 2)
                .OrderByDescending(g => g.Key)
                .Take(2)
                .Select(g => g.Key)
                .ToArray();

            return pairRanks.Length < 2 ? new List<int>() : IndicesOfRanks(cards, pairRanks);
        }
    }
}
