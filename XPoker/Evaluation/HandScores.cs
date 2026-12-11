using XPoker.Enums;

namespace XPoker.Evaluation
{
    // Single source of truth for base chips and multiplier of each hand rank
    public static class HandScores
    {
        public static (int chips, int mult) GetBaseScore(HandRank rank)
        {
            return rank switch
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
    }
}
