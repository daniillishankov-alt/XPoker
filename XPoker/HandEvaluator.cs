using System;
using System.Collections.Generic;
using System.Linq;
using XPoker.Enums;

namespace XPoker
{
    public class HandEvaluation
    {
        public HandRank Rank { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public List<int> HighCards { get; set; } = new();
        public List<int> CardsInCombo { get; set; } = new();

        public (int chips, int mult) GetBaseScore()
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

        public override string ToString()
        {
            if (!string.IsNullOrWhiteSpace(DisplayName))
            {
                return DisplayName;
            }

            return Rank switch
            {
                HandRank.HighCard => "High Card",
                HandRank.OnePair => "One Pair",
                HandRank.TwoPair => "Two Pair",
                HandRank.ThreeOfAKind => "Three of a Kind",
                HandRank.Straight => "Straight",
                HandRank.Flush => "Flush",
                HandRank.FullHouse => "Full House",
                HandRank.FourOfAKind => "Four of a Kind",
                HandRank.StraightFlush => "Straight Flush",
                HandRank.RoyalFlush => "Royal flush",
                _ => "UNKNOWN"
            };
        }
    }

    public static class HandEvaluator
    {
        // Ordered from highest/most specific combination down to HighCard so foreach matches best first
        public static readonly List<IHandType> HandTypes = new()
        {
            new RoyalFlushHandType(),
            new StraightFlushHandType(),
            new FourOfAKindHandType(),
            new FullHouseHandType(),
            new FlushHandType(),
            new StraightHandType(),
            new ThreeOfAKindHandType(),
            new TwoPairHandType(),
            new OnePairHandType(),
            new HighCardHandType()
        };

        public static HandEvaluation Evaluate(IReadOnlyList<ICard> cards)
        {
            if (cards == null || cards.Count == 0)
            {
                return new HandEvaluation { Rank = HandRank.HighCard, DisplayName = "High Card" };
            }

            if (cards.Count > 5)
            {
                return EvaluateBestFiveCardHand(cards);
            }

            return EvaluateFiveOrFewerCards(cards);
        }

        private static HandEvaluation EvaluateBestFiveCardHand(IReadOnlyList<ICard> cards)
        {
            HandEvaluation? bestEval = null;

            foreach (int[] comboIndices in GetCombinations(cards.Count, 5))
            {
                List<ICard> subset = comboIndices.Select(idx => cards[idx]).ToList();
                HandEvaluation subsetEval = EvaluateFiveOrFewerCards(subset);

                subsetEval.CardsInCombo = subsetEval.CardsInCombo
                    .Select(subIdx => comboIndices[subIdx])
                    .ToList();

                if (bestEval == null || CompareEvaluations(subsetEval, bestEval) > 0)
                {
                    bestEval = subsetEval;
                }
            }

            return bestEval ?? EvaluateFiveOrFewerCards(cards);
        }

        private static IEnumerable<int[]> GetCombinations(int n, int k)
        {
            int[] indices = new int[k];
            for (int i = 0; i < k; i++)
            {
                indices[i] = i;
            }

            while (true)
            {
                yield return (int[])indices.Clone();

                int i = k - 1;
                while (i >= 0 && indices[i] == n - k + i)
                {
                    i--;
                }

                if (i < 0)
                {
                    yield break;
                }

                indices[i]++;
                for (int j = i + 1; j < k; j++)
                {
                    indices[j] = indices[j - 1] + 1;
                }
            }
        }

        private static int CompareEvaluations(HandEvaluation a, HandEvaluation b)
        {
            if (a.Rank != b.Rank)
            {
                return a.Rank.CompareTo(b.Rank);
            }

            int count = Math.Max(a.HighCards.Count, b.HighCards.Count);
            for (int i = 0; i < count; i++)
            {
                int valA = i < a.HighCards.Count ? a.HighCards[i] : 0;
                int valB = i < b.HighCards.Count ? b.HighCards[i] : 0;
                if (valA != valB)
                {
                    return valA.CompareTo(valB);
                }
            }

            return 0;
        }

        private static HandEvaluation EvaluateFiveOrFewerCards(IReadOnlyList<ICard> cards)
        {
            List<int> highCards = cards
                .OrderByDescending(c => c.Rank)
                .Select(c => (int)c.Rank)
                .ToList();

            foreach (IHandType handType in HandTypes)
            {
                if (handType.IsMatch(cards))
                {
                    return new HandEvaluation
                    {
                        Rank = handType.Rank,
                        DisplayName = handType.Name,
                        HighCards = highCards,
                        CardsInCombo = handType.GetContributingCardIndices(cards)
                    };
                }
            }

            int highestIndex = 0;
            for (int i = 1; i < cards.Count; i++)
            {
                if (cards[i].Rank > cards[highestIndex].Rank)
                {
                    highestIndex = i;
                }
            }

            return new HandEvaluation
            {
                Rank = HandRank.HighCard,
                DisplayName = "High Card",
                HighCards = highCards,
                CardsInCombo = cards.Count > 0 ? [highestIndex] : []
            };
        }
    }
}