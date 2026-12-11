using XPoker.Enums;
using XPoker.Models;

namespace XPoker.Evaluation.ECombo
{
    // Helper base class with shared rank/straight/flush utilities for hand types
    public abstract class HandTypeBase : IHandType
    {
        public abstract HandRank Rank { get; }
        public abstract string Name { get; }

        public virtual (int chips, int mult) GetBaseScore() => HandScores.GetBaseScore(Rank);

        public abstract bool IsMatch(IReadOnlyList<ICard> cards);
        public abstract List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards);

        // Indices of all cards, used by hand types where every card contributes
        protected List<int> AllIndicesIfMatch(IReadOnlyList<ICard> cards)
        {
            return IsMatch(cards) ? Enumerable.Range(0, cards.Count).ToList() : new List<int>();
        }

        // Highest rank that appears at least minCount times, or null
        protected static Rank? FindHighestGroupRank(IReadOnlyList<ICard> cards, int minCount, Rank? exclude = null)
        {
            return cards
                .GroupBy(c => c.Rank)
                .Where(g => g.Count() >= minCount && g.Key != exclude)
                .OrderByDescending(g => g.Key)
                .Select(g => (Rank?)g.Key)
                .FirstOrDefault();
        }

        protected static List<int> IndicesOfRanks(IReadOnlyList<ICard> cards, params Rank[] ranks)
        {
            return Enumerable.Range(0, cards.Count)
                .Where(i => ranks.Contains(cards[i].Rank))
                .ToList();
        }

        protected static bool HasFiveCardFlush(IReadOnlyList<ICard> cards)
        {
            if (cards.Count != 5)
            {
                return false;
            }

            ICard? reference = cards.FirstOrDefault(c => !c.IsWild);
            return reference == null || cards.All(c => c.IsWild || c.Suit == reference.Suit);
        }

        protected static bool TryGetStraightHighRank(IReadOnlyList<ICard> cards, out int highRank)
        {
            highRank = 0;
            if (cards.Count != 5)
            {
                return false;
            }

            List<int> distinctDesc = cards
                .Select(c => (int)c.Rank)
                .Distinct()
                .OrderByDescending(r => r)
                .ToList();

            if (distinctDesc.Count != 5)
            {
                return false;
            }

            // Standard straight with Ace high (14)
            if (distinctDesc[0] - distinctDesc[4] == 4)
            {
                highRank = distinctDesc[0];
                return true;
            }

            // Wheel straight (A-2-3-4-5): treat Ace as low so the straight is 5-high
            if (distinctDesc[0] == 14 && distinctDesc[1] == 5)
            {
                highRank = 5;
                return true;
            }

            return false;
        }
    }
}
