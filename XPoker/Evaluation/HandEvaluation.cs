using XPoker.Enums;
using XPoker.Evaluation.ECombo;

namespace XPoker.Evaluation
{
    public class HandEvaluation
    {
        public HandRank Rank { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public List<int> HighCards { get; set; } = new();
        public List<int> CardsInCombo { get; set; } = new();

        public (int chips, int mult) GetBaseScore() => HandScores.GetBaseScore(Rank);

        public override string ToString()
        {
            if (!string.IsNullOrWhiteSpace(DisplayName))
            {
                return DisplayName;
            }

            return HandEvaluator.HandTypes.FirstOrDefault(h => h.Rank == Rank)?.Name ?? "UNKNOWN";
        }
    }
}
