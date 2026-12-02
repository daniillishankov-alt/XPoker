using System;
using System.Collections.Generic;
using System.Linq;
using XPoker.Enums;

namespace XPoker
{
    // Interface for poker hand types evaluated against played cards
    public interface IHandType
    {
        HandRank Rank { get; }
        string Name { get; }

        // Returns the base chips and multiplier for this hand type
        (int chips, int mult) GetBaseScore();

        // Returns true if the provided cards match this hand type
        bool IsMatch(IReadOnlyList<ICard> cards);

        // Filters and returns indices in the source card list that contribute to this hand type
        List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards);
    }

    // Helper base class with shared rank/straight/flush utilities for hand types
    public abstract class HandTypeBase : IHandType
    {
        public abstract HandRank Rank { get; }
        public abstract string Name { get; }

        public virtual (int chips, int mult) GetBaseScore()
        {
            return Rank switch
            {
                HandRank.HighCard => (5, 1),
                HandRank.OnePair => (10, 2),
                HandRank.TwoPair => (20, 2),
                HandRank.ThreeOfAKind => (30, 3),
                HandRank.Straight => (30, 4),
                HandRank.Flush => (35, 4),
                HandRank.FullHouse => (40, 4),
                HandRank.FourOfAKind => (60, 7),
                HandRank.StraightFlush => (100, 8),
                HandRank.RoyalFlush => (100, 10),
                _ => (5, 1)
            };
        }

        public abstract bool IsMatch(IReadOnlyList<ICard> cards);
        public abstract List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards);

        protected static bool HasFiveCardFlush(IReadOnlyList<ICard> cards)
        {
            return cards.Count == 5 && cards.All(c => c.Suit == cards[0].Suit);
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

            // Wheel straight (A-2-3-4-5): treat Ace as low (1) so the straight is 5-high
            bool hasWheelCards = distinctDesc[0] == 14 &&
                                 distinctDesc[1] == 5 &&
                                 distinctDesc[2] == 4 &&
                                 distinctDesc[3] == 3 &&
                                 distinctDesc[4] == 2;

            if (hasWheelCards)
            {
                highRank = 5;
                return true;
            }

            return false;
        }
    }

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

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            return IsMatch(cards) ? Enumerable.Range(0, cards.Count).ToList() : new List<int>();
        }
    }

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

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            return IsMatch(cards) ? Enumerable.Range(0, cards.Count).ToList() : new List<int>();
        }
    }

    public sealed class FourOfAKindHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.FourOfAKind;
        public override string Name => "Four of a Kind";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            return cards.GroupBy(c => c.Rank).Any(g => g.Count() >= 4);
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            Rank? quadRank = cards
                .GroupBy(c => c.Rank)
                .Where(g => g.Count() >= 4)
                .OrderByDescending(g => g.Key)
                .Select(g => (Rank?)g.Key)
                .FirstOrDefault();

            if (!quadRank.HasValue)
            {
                return new List<int>();
            }

            return Enumerable.Range(0, cards.Count)
                .Where(i => cards[i].Rank == quadRank.Value)
                .ToList();
        }
    }

    public sealed class FullHouseHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.FullHouse;
        public override string Name => "Full House";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            var groups = cards.GroupBy(c => c.Rank).Select(g => g.Count()).ToList();
            return groups.Any(count => count >= 3) && groups.Count(count => count >= 2) >= 2;
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            if (!IsMatch(cards))
            {
                return new List<int>();
            }

            Rank tripsRank = cards
                .GroupBy(c => c.Rank)
                .Where(g => g.Count() >= 3)
                .OrderByDescending(g => g.Key)
                .First()
                .Key;

            Rank pairRank = cards
                .GroupBy(c => c.Rank)
                .Where(g => g.Key != tripsRank && g.Count() >= 2)
                .OrderByDescending(g => g.Key)
                .First()
                .Key;

            return Enumerable.Range(0, cards.Count)
                .Where(i => cards[i].Rank == tripsRank || cards[i].Rank == pairRank)
                .ToList();
        }
    }

    public sealed class FlushHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.Flush;
        public override string Name => "Flush";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            return HasFiveCardFlush(cards);
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            return IsMatch(cards) ? Enumerable.Range(0, cards.Count).ToList() : new List<int>();
        }
    }

    public sealed class StraightHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.Straight;
        public override string Name => "Straight";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            return TryGetStraightHighRank(cards, out _);
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            return IsMatch(cards) ? Enumerable.Range(0, cards.Count).ToList() : new List<int>();
        }
    }

    public sealed class ThreeOfAKindHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.ThreeOfAKind;
        public override string Name => "Three of a Kind";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            return cards.GroupBy(c => c.Rank).Any(g => g.Count() >= 3);
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            Rank? tripsRank = cards
                .GroupBy(c => c.Rank)
                .Where(g => g.Count() >= 3)
                .OrderByDescending(g => g.Key)
                .Select(g => (Rank?)g.Key)
                .FirstOrDefault();

            if (!tripsRank.HasValue)
            {
                return new List<int>();
            }

            return Enumerable.Range(0, cards.Count)
                .Where(i => cards[i].Rank == tripsRank.Value)
                .ToList();
        }
    }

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
            List<Rank> pairRanks = cards
                .GroupBy(c => c.Rank)
                .Where(g => g.Count() >= 2)
                .OrderByDescending(g => g.Key)
                .Take(2)
                .Select(g => g.Key)
                .ToList();

            if (pairRanks.Count < 2)
            {
                return new List<int>();
            }

            return Enumerable.Range(0, cards.Count)
                .Where(i => pairRanks.Contains(cards[i].Rank))
                .ToList();
        }
    }

    public sealed class OnePairHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.OnePair;
        public override string Name => "One Pair";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            return cards.GroupBy(c => c.Rank).Any(g => g.Count() >= 2);
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            Rank? pairRank = cards
                .GroupBy(c => c.Rank)
                .Where(g => g.Count() >= 2)
                .OrderByDescending(g => g.Key)
                .Select(g => (Rank?)g.Key)
                .FirstOrDefault();

            if (!pairRank.HasValue)
            {
                return new List<int>();
            }

            return Enumerable.Range(0, cards.Count)
                .Where(i => cards[i].Rank == pairRank.Value)
                .ToList();
        }
    }

    public sealed class HighCardHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.HighCard;
        public override string Name => "High Card";

        public override bool IsMatch(IReadOnlyList<ICard> cards)
        {
            return cards.Count > 0;
        }

        public override List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards)
        {
            if (cards.Count == 0)
            {
                return new List<int>();
            }

            int bestIndex = 0;
            for (int i = 1; i < cards.Count; i++)
            {
                if (cards[i].Rank > cards[bestIndex].Rank)
                {
                    bestIndex = i;
                }
            }

            return new List<int> { bestIndex };
        }
    }
}