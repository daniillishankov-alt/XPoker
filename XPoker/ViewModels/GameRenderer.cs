using XPoker.Models;
using XPoker.Models.Modified_Cards;

namespace XPoker.ViewModels
{
    // Console rendering for the ViewModel state
    public static class GameRenderer
    {
        public static void Render(ViewModel vm)
        {
            Console.Clear();

            if (vm.IsGameOver)
            {
                RenderGameOver(vm);
                return;
            }

            if (vm.IsRoundFinished && vm.IsRoundWon)
            {
                RenderRoundCleared(vm);
                return;
            }

            if (!vm.IsHandActive)
            {
                RenderShop(vm);
                return;
            }

            RenderHand(vm);
        }

        private static void RenderGameOver(ViewModel vm)
        {
            DrawHeader("🎮 GAME OVER 🎮");
            if (vm.IsGameWon)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n  🏆 VICTORY! You defeated all rounds!");
                Console.WriteLine($"  Final Money: {vm.Money}💰");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n  💀 DEFEAT! You couldn't complete all rounds.");
                Console.WriteLine($"  Score: {vm.Score} / {vm.TargetScore}");
            }
            Console.ResetColor();
            Console.WriteLine("\n  Thanks for playing!");
        }

        private static void RenderRoundCleared(ViewModel vm)
        {
            DrawHeader("🏆 ROUND CLEARED 🏆");
            Console.WriteLine($"\n  You defeated round {vm.CurrentRound}!");
            Console.WriteLine($"  Final Score: {vm.Score}");
            Console.WriteLine($"  Money Earned: {GameConstants.ROUND_COMPLETION_MONEY}💰");
            Console.WriteLine("\n  [n] Next round");
        }

        private static void RenderShop(ViewModel vm)
        {
            DrawHeader($"⚔️  ROUND {vm.CurrentRound} ⚔️");
            Console.WriteLine($"\n  Target Score: {vm.TargetScore} 🎯");
            Console.WriteLine($"  Current Money: {vm.Money}💰");
            Console.WriteLine($"  Applied Enhancements: {vm.AppliedEnhancementsText}");

            if (vm.ShopItems.Count > 0)
            {
                Console.WriteLine("\n  🛒 SHOP:");
                for (int i = 0; i < vm.ShopItems.Count; i++)
                {
                    string affordability = vm.ShopItems[i].Cost <= vm.Money ? "✅" : "❌";
                    Console.WriteLine($"  [{i + 1}] {vm.ShopItems[i]} {affordability}");
                }
            }

            if (!string.IsNullOrEmpty(vm.StatusMessage))
            {
                Console.WriteLine($"\n  {vm.StatusMessage}");
            }

            Console.WriteLine("\n  [1..3] Buy item | [s] Start round");
        }

        private static void RenderHand(ViewModel vm)
        {
            DrawHeader($"🎰 Hand {vm.HandNumber} / {GameConstants.HANDS_PER_ROUND} (Round {vm.CurrentRound})");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  🎯 Score Needed: {vm.ScoreNeeded}\n");
            Console.WriteLine($"  💰 Round Score: {vm.Score} / {vm.TargetScore}");
            Console.ResetColor();
            Console.WriteLine($"  Hands left: {vm.HandsLeft} | Discards: {vm.DiscardsLeft} | Money: {vm.Money}💰\n");

            DrawCards(vm.CurrentHand, vm.SelectedCardIndices, vm.ComboHandIndices);

            string selectedLabel = vm.SelectedCardIndices.Count > 0
                ? string.Join(", ", vm.SelectedCardIndices.Select(i => i + 1))
                : $"All (up to {ViewModel.MaxSelectedCards} selectable)";

            Console.WriteLine("  ┌────────────────────────────────────────────────────────┐");
            Console.WriteLine($"  │ Selected: {selectedLabel,-45}");
            Console.WriteLine($"  │ Combo: {vm.CurrentEvaluation,-42}");
            Console.WriteLine($"  │ Base: {vm.BaseScore.chips} chips x {vm.BaseScore.mult} mult");
            Console.WriteLine($"  │ Predicted Score: {vm.PredictedScore}🎯{"",-27}");
            Console.WriteLine("  └────────────────────────────────────────────────────────┘\n");

            if (vm.LastScoreBreakdown != null)
            {
                Console.WriteLine($"  Last Hand: {vm.LastScoreBreakdown.FinalScore} pts ({vm.LastScoreBreakdown.TotalChips} chips × {vm.LastScoreBreakdown.TotalMultiplier} mult)");
            }

            if (!string.IsNullOrEmpty(vm.StatusMessage))
            {
                Console.WriteLine($"  {vm.StatusMessage}");
            }

            Console.WriteLine("\n  [s] Select cards (1..5) | [p] Play hand | [d] Discard | [q] Quit round");
        }

        private static void DrawHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("==========================================================");
            Console.WriteLine($"  {title}");
            Console.WriteLine("==========================================================");
            Console.ResetColor();
        }

        private static ConsoleColor GetCardColor(ICard card, bool isSelected, bool isInCombo)
        {
            if (isSelected && isInCombo) return ConsoleColor.Green;
            if (isSelected) return ConsoleColor.Yellow;
            if (isInCombo) return ConsoleColor.Cyan;

            return card switch
            {
                BonusCard => ConsoleColor.DarkYellow,
                MultCard => ConsoleColor.Magenta,
                WildCard => ConsoleColor.DarkRed,
                GlassCard => ConsoleColor.DarkCyan,
                _ => ConsoleColor.Gray
            };
        }

        private static string GetBadge(ICard card) => card switch
        {
            BonusCard => $"+{BonusCard.BonusPoints}",
            MultCard => $"+{MultCard.MultiplierFactor - 1}m",
            GlassCard => $"×{GlassCard.ComboMultiplierFactor}",
            _ => string.Empty
        };

        // Renders ASCII cards with distinct colors and tags for selected cards ([SEL]) and combo cards ([CMB])
        private static void DrawCards(List<ICard> hand, List<int> selectedIndices, List<int> comboIndices)
        {
            string[] topLines = new string[5];

            for (int i = 0; i < hand.Count; i++)
            {
                ICard card = hand[i];
                string rank = card.GetRankStr();
                char suit = card.GetSuitChar();
                string padding = rank.Length == 1 ? " " : string.Empty;

                bool isSelected = selectedIndices.Contains(i);
                bool isInCombo = comboIndices.Contains(i);

                string borderTop = isSelected ? "╔═══════╗ " : isInCombo ? "╭───────╮ " : "┌───────┐ ";
                string borderMid = isSelected ? "║" : "│";
                string borderBot = isSelected ? "╚═══════╝ " : isInCombo ? "╰───────╯ " : "└───────┘ ";

                ConsoleColor cardColor = GetCardColor(card, isSelected, isInCombo);

                string badge = GetBadge(card);
                string suitRow = badge.Length > 0
                    ? $" {suit} {badge,-3} "
                    : $"   {suit}   ";

                string[] cardArt =
                {
                    borderTop,
                    $"{borderMid} {rank}{padding}    {borderMid} ",
                    $"{borderMid}{suitRow}{borderMid} ",
                    $"{borderMid}    {padding}{rank} {borderMid} ",
                    borderBot
                };

                for (int row = 0; row < 5; row++)
                {
                    topLines[row] += $"<c:{(int)cardColor}>{cardArt[row]}";
                }
            }

            for (int row = 0; row < 5; row++)
            {
                Console.Write("  ");
                foreach (string segment in topLines[row].Split("<c:", StringSplitOptions.RemoveEmptyEntries))
                {
                    int sep = segment.IndexOf('>');
                    Console.ForegroundColor = (ConsoleColor)int.Parse(segment[..sep]);
                    Console.Write(segment[(sep + 1)..]);
                }
                Console.ResetColor();
                Console.WriteLine();
            }

            Console.Write("  ");
            for (int i = 0; i < hand.Count; i++)
            {
                Console.Write($"   [{i + 1}]    ");
            }
            Console.WriteLine();

            if (selectedIndices.Count > 0 || comboIndices.Count > 0)
            {
                Console.Write("  ");
                for (int i = 0; i < hand.Count; i++)
                {
                    bool isSelected = selectedIndices.Contains(i);
                    bool isInCombo = comboIndices.Contains(i);

                    if (isSelected && isInCombo)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("[SEL+CMB]");
                    }
                    else if (isSelected)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("  [SEL]  ");
                    }
                    else if (isInCombo)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("  [CMB]  ");
                    }
                    else
                    {
                        Console.Write("           ");
                    }
                    Console.ResetColor();
                }
                Console.WriteLine();
            }

            string chipsLine = hand
                .Select(t => $"({t.GetChipValue()}🔵)")
                .Aggregate("  ", (current, chipVal) => current + $"{chipVal.PadLeft(6),-9} ");
            Console.WriteLine(chipsLine);
            Console.WriteLine("  Legend: Yellow/[SEL] = Selected | Cyan/[CMB] = In Combo | Green/[SEL+CMB] = Both");
            Console.WriteLine("          DarkYellow/+10 = Bonus card | Magenta/+1m = +1 mult in combo\n");
        }
    }
}
