using XPoker.Evaluation;
using XPoker.Models;

namespace XPoker.ViewModels
{
    public static class ScoreCalculator
    {
        // Calculates score breakdown using each combo card's Score (Points and Multiplier)
        public static UI.ScoreBreakdown Calculate(GameSession model, HandEvaluation eval, (int chips, int mult) baseScore, IReadOnlyList<ICard> cards)
        {
            eval.CardsInCombo ??= new List<int>();

            int cardChips = 0;
            int cardMultBonus = 0;
            int comboMultFactor = 1;

            foreach (int idx in eval.CardsInCombo.Where(i => i >= 0 && i < cards.Count).Distinct())
            {
                Score cardScore = cards[idx].GetScore();
                cardChips += cardScore.Points;
                comboMultFactor *= cardScore.ComboMultiplierFactor;

                if (cardScore.Multiplier > 1)
                {
                    cardMultBonus += cardScore.Multiplier - 1;
                }
            }

            int handBonusChips = model.HandChipsBonus.TryGetValue(eval.Rank, out int hChips) ? hChips : 0;
            int multBonus = model.HandMultiplierBonus.TryGetValue(eval.Rank, out int mBonus) ? mBonus : 0;

            int totalChips = baseScore.chips + cardChips + handBonusChips;
            int totalMult = (baseScore.mult + multBonus + cardMultBonus) * comboMultFactor;

            return new UI.ScoreBreakdown
            {
                BaseChips = baseScore.chips,
                CardChipsInCombo = cardChips,
                TotalChips = totalChips,
                BaseMultiplier = baseScore.mult,
                TotalMultiplier = totalMult,
                CardsInComboCount = eval.CardsInCombo.Count,
                FinalScore = totalChips * totalMult
            };
        }
    }
}
