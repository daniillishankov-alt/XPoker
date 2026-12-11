using XPoker.Enums;
using XPoker.Models;

namespace XPoker.Evaluation.ECombo
{
    public sealed class HighCardHandType : HandTypeBase
    {
        public override HandRank Rank => HandRank.HighCard;
        public override string Name => "High Card";

        public override bool IsMatch(IReadOnlyList<ICard> cards) => cards.Count > 0;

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
