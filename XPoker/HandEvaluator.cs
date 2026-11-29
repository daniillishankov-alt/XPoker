using System;
using System.Collections.Generic;
using System.Linq;

namespace XPoker
{
    public class HandEvaluation
    {
        public HandRank Rank { get; set; }
        public List<int> HighCards { get; set; } = new();
        public List<int> CardsInCombo { get; set; } = new(); // Indices in the source hand contributing to the combo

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
        public static HandEvaluation Evaluate(List<Card> cards)
        {
            if (cards == null || cards.Count == 0)
            {
                return new HandEvaluation { Rank = HandRank.HighCard };
            }

            // Evaluate the best 5-card combination when more than 5 cards are in hand
            if (cards.Count > 5)
            {
                return EvaluateBestFiveCardHand(cards);
            }

            return EvaluateFiveOrFewerCards(cards);
        }

        private static HandEvaluation EvaluateBestFiveCardHand(List<Card> cards)
        {
            HandEvaluation? bestEval = null;

            foreach (int[] comboIndices in GetCombinations(cards.Count, 5))
            {
                List<Card> subset = comboIndices.Select(idx => cards[idx]).ToList();
                HandEvaluation subsetEval = EvaluateFiveOrFewerCards(subset);

                // Remap subset indices back to indices in the original hand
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

        private static HandEvaluation EvaluateFiveOrFewerCards(List<Card> cards)
        {
            var sorted = cards.OrderByDescending(c => c.Rank).ToList();

            // Flush and Straight require exactly 5 cards
            bool isFlush = cards.Count == 5 && cards.All(c => c.Suit == cards[0].Suit);

            bool isStraight = false;
            var distinctRanks = sorted.Select(c => (int)c.Rank).Distinct().ToList();
            int straightHighRank = 0;

            if (cards.Count == 5 && distinctRanks.Count == 5)
            {
                if (distinctRanks[0] - distinctRanks[4] == 4)
                {
                    isStraight = true;
                    straightHighRank = distinctRanks[0];
                }
                else if (distinctRanks[0] == (int)Rank.Ace &&
                         distinctRanks[1] == 5 &&
                         distinctRanks[2] == 4 &&
                         distinctRanks[3] == 3 &&
                         distinctRanks[4] == 2)
                {
                    // Ace-low wheel straight (A-2-3-4-5) has a high rank of 5
                    isStraight = true;
                    straightHighRank = 5;
                }
            }

            if (isFlush && isStraight)
            {
                var eval = straightHighRank == (int)Rank.Ace
                    ? new HandEvaluation { Rank = HandRank.RoyalFlush }
                    : new HandEvaluation { Rank = HandRank.StraightFlush, HighCards = [straightHighRank] };
                eval.CardsInCombo = Enumerable.Range(0, cards.Count).ToList();
                return eval;
            }

            var groups = sorted.GroupBy(c => c.Rank)
                               .OrderByDescending(g => g.Count())
                               .ThenByDescending(g => g.Key)
                               .ToList();

            switch (groups[0].Count())
            {
                case 4:
                    {
                        var cardsInCombo = Enumerable.Range(0, cards.Count)
                            .Where(i => cards[i].Rank == groups[0].Key)
                            .ToList();
                        return new HandEvaluation
                        {
                            Rank = HandRank.FourOfAKind,
                            HighCards = [(int)groups[0].Key, groups.Count > 1 ? (int)groups[1].Key : 0],
                            CardsInCombo = cardsInCombo
                        };
                    }
                case 3 when groups.Count > 1 && groups[1].Count() == 2:
                    {
                        var cardsInCombo = Enumerable.Range(0, cards.Count)
                            .Where(i => cards[i].Rank == groups[0].Key || cards[i].Rank == groups[1].Key)
                            .ToList();
                        return new HandEvaluation
                        {
                            Rank = HandRank.FullHouse,
                            HighCards = [(int)groups[0].Key, (int)groups[1].Key],
                            CardsInCombo = cardsInCombo
                        };
                    }
            }

            if (isFlush)
            {
                return new HandEvaluation
                {
                    Rank = HandRank.Flush,
                    HighCards = sorted.Select(c => (int)c.Rank).ToList(),
                    CardsInCombo = Enumerable.Range(0, cards.Count).ToList()
                };
            }

            if (isStraight)
            {
                return new HandEvaluation
                {
                    Rank = HandRank.Straight,
                    HighCards = [straightHighRank],
                    CardsInCombo = Enumerable.Range(0, cards.Count).ToList()
                };
            }

            switch (groups[0].Count())
            {
                case 3:
                    {
                        var cardsInCombo = Enumerable.Range(0, cards.Count)
                            .Where(i => cards[i].Rank == groups[0].Key)
                            .ToList();
                        var high = new List<int> { (int)groups[0].Key };
                        high.AddRange(groups.Skip(1).Select(g => (int)g.Key));
                        return new HandEvaluation
                        {
                            Rank = HandRank.ThreeOfAKind,
                            HighCards = high,
                            CardsInCombo = cardsInCombo
                        };
                    }
                case 2 when groups.Count > 1 && groups[1].Count() == 2:
                    {
                        var cardsInCombo = Enumerable.Range(0, cards.Count)
                            .Where(i => cards[i].Rank == groups[0].Key || cards[i].Rank == groups[1].Key)
                            .ToList();
                        var high = new List<int> { (int)groups[0].Key, (int)groups[1].Key };
                        if (groups.Count > 2)
                        {
                            high.Add((int)groups[2].Key);
                        }
                        return new HandEvaluation
                        {
                            Rank = HandRank.TwoPair,
                            HighCards = high,
                            CardsInCombo = cardsInCombo
                        };
                    }
            }

            if (groups[0].Count() == 2)
            {
                var cardsInCombo = Enumerable.Range(0, cards.Count)
                    .Where(i => cards[i].Rank == groups[0].Key)
                    .ToList();
                var high = new List<int> { (int)groups[0].Key };
                high.AddRange(groups.Skip(1).Select(g => (int)g.Key));
                return new HandEvaluation
                {
                    Rank = HandRank.OnePair,
                    HighCards = high,
                    CardsInCombo = cardsInCombo
                };
            }

            var highestCard = sorted[0];
            int highestCardIndex = Enumerable.Range(0, cards.Count)
                .First(i => ReferenceEquals(cards[i], highestCard));

            return new HandEvaluation
            {
                Rank = HandRank.HighCard,
                HighCards = sorted.Select(c => (int)c.Rank).ToList(),
                CardsInCombo = [highestCardIndex]
            };
        }
    }
}