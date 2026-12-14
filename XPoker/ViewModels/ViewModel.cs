using XPoker.Enums;
using XPoker.Evaluation;
using XPoker.Models;
using XPoker.Models.Modified_Cards;

namespace XPoker.ViewModels
{
    public class ViewModel
    {
        public const int MaxSelectedCards = 5;

        private readonly GameSession _model;
        private readonly Shop _shop;
        private readonly Deck _deck;

        public ViewModel(GameSession? model = null, Shop? shop = null, Deck? deck = null)
        {
            _model = model ?? new GameSession();
            _shop = shop ?? new Shop();
            _deck = deck ?? new Deck();

            RetrieveData();
        }

        // Properties holding display data for the console UI
        public int CurrentRound { get; private set; }
        public int TargetScore { get; private set; }
        public int Score { get; private set; }
        public int ScoreNeeded { get; private set; }
        public int HandsLeft { get; private set; }
        public int Money { get; private set; }
        public int DiscardsLeft { get; private set; }
        public int HandNumber { get; private set; } = 1;
        public string AppliedEnhancementsText { get; private set; } = "None";

        public List<ICard> CurrentHand { get; private set; } = new();
        public List<int> SelectedCardIndices { get; private set; } = new(); // 0-based indices of cards chosen for play (up to 5)
        public List<int> ComboHandIndices { get; private set; } = new(); // Indices in CurrentHand that contribute to the evaluated combo
        public List<Enhancement> ShopItems { get; private set; } = new();
        public HandEvaluation? CurrentEvaluation { get; private set; }
        public (int chips, int mult) BaseScore { get; private set; }
        public int PredictedScore { get; private set; }
        public UI.ScoreBreakdown? LastScoreBreakdown { get; private set; }
        public string StatusMessage { get; private set; } = string.Empty;

        public bool IsGameOver { get; private set; }
        public bool IsRoundWon { get; private set; }
        public bool IsGameWon { get; private set; }

        private bool _isHandActive;
        private bool _roundFinished;

        // Returns the cards currently targeted for evaluation/play (up to 5 selected cards, or full hand if none selected)
        private List<ICard> GetActiveCardsForPlay()
        {
            if (SelectedCardIndices.Count == 0)
            {
                return CurrentHand;
            }

            return SelectedCardIndices
                .Where(idx => idx >= 0 && idx < CurrentHand.Count)
                .Select(idx => CurrentHand[idx])
                .ToList();
        }

        // Copies state from the model into ViewModel properties
        public void RetrieveData()
        {
            CurrentRound = _model.CurrentRound;
            TargetScore = _model.GetTargetScore();
            Score = _model.Score;
            ScoreNeeded = Math.Max(0, TargetScore - Score);
            HandsLeft = _model.HandsLeft;
            Money = _model.Money;
            AppliedEnhancementsText = _model.AppliedEnhancements.Count > 0
                ? string.Join(", ", _model.AppliedEnhancements)
                : "None";

            SelectedCardIndices = SelectedCardIndices
                .Where(idx => idx >= 0 && idx < CurrentHand.Count)
                .Distinct()
                .Take(MaxSelectedCards)
                .ToList();

            IsGameWon = CurrentRound > GameConstants.MAX_ROUNDS;
            IsGameOver = IsGameWon || (_roundFinished && !IsRoundWon && CurrentRound <= GameConstants.MAX_ROUNDS);

            ComboHandIndices.Clear();
            List<ICard> activeCards = GetActiveCardsForPlay();
            if (activeCards.Count > 0)
            {
                List<Card> evalCards = activeCards.OfType<Card>().ToList();
                HandEvaluation eval = HandEvaluator.Evaluate(evalCards);
                eval.CardsInCombo ??= new List<int>();
                CurrentEvaluation = eval;
                BaseScore = eval.GetBaseScore();
                PredictedScore = CalculateBreakdown(eval, BaseScore, activeCards).FinalScore;

                // Map combo indices from activeCards back to indices in CurrentHand
                if (SelectedCardIndices.Count == 0)
                {
                    ComboHandIndices = eval.CardsInCombo
                        .Where(idx => idx >= 0 && idx < CurrentHand.Count)
                        .Distinct()
                        .ToList();
                }
                else
                {
                    ComboHandIndices = eval.CardsInCombo
                        .Where(subIdx => subIdx >= 0 && subIdx < SelectedCardIndices.Count)
                        .Select(subIdx => SelectedCardIndices[subIdx])
                        .Distinct()
                        .ToList();
                }
            }
            else
            {
                CurrentEvaluation = null;
                BaseScore = (0, 0);
                PredictedScore = 0;
            }
        }

        // Main game loop: renders the current state, then handles user input
        public void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            StartRound();

            while (!IsGameOver)
            {
                Render();
                HandleUserInput();
            }
        }

        // Clears the console and renders the current game state
        public void Render()
        {
            Console.Clear();

            if (IsGameOver)
            {
                DrawHeader("🎮 GAME OVER 🎮");
                if (IsGameWon)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n  🏆 VICTORY! You defeated all rounds!");
                    Console.WriteLine($"  Final Money: {Money}💰");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n  💀 DEFEAT! You couldn't complete all rounds.");
                    Console.WriteLine($"  Score: {Score} / {TargetScore}");
                }
                Console.ResetColor();
                Console.WriteLine("\n  Thanks for playing!");
                return;
            }

            if (_roundFinished && IsRoundWon)
            {
                DrawHeader("🏆 ROUND CLEARED 🏆");
                Console.WriteLine($"\n  You defeated round {CurrentRound}!");
                Console.WriteLine($"  Final Score: {Score}");
                Console.WriteLine($"  Money Earned: {GameConstants.ROUND_COMPLETION_MONEY}💰");
                Console.WriteLine("\n  [n] Next round");
                return;
            }

            if (!_isHandActive)
            {
                DrawHeader($"⚔️  ROUND {CurrentRound} ⚔️");
                Console.WriteLine($"\n  Target Score: {TargetScore} 🎯");
                Console.WriteLine($"  Current Money: {Money}💰");
                Console.WriteLine($"  Applied Enhancements: {AppliedEnhancementsText}");

                if (ShopItems.Count > 0)
                {
                    Console.WriteLine("\n  🛒 SHOP:");
                    for (int i = 0; i < ShopItems.Count; i++)
                    {
                        string affordability = ShopItems[i].Cost <= Money ? "✅" : "❌";
                        Console.WriteLine($"  [{i + 1}] {ShopItems[i]} {affordability}");
                    }
                }

                if (!string.IsNullOrEmpty(StatusMessage))
                {
                    Console.WriteLine($"\n  {StatusMessage}");
                }

                Console.WriteLine("\n  [1..3] Buy item | [s] Start round");
                return;
            }

            DrawHeader($"🎰 Hand {HandNumber} / {GameConstants.HANDS_PER_ROUND} (Round {CurrentRound})");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  🎯 Score Needed: {ScoreNeeded}\n");
            Console.WriteLine($"  💰 Round Score: {Score} / {TargetScore}");
            Console.ResetColor();
            Console.WriteLine($"  Hands left: {HandsLeft} | Discards: {DiscardsLeft} | Money: {Money}💰\n");

            DrawCards(CurrentHand, SelectedCardIndices, ComboHandIndices);

            string selectedLabel = SelectedCardIndices.Count > 0
                ? string.Join(", ", SelectedCardIndices.Select(i => i + 1))
                : $"All (up to {MaxSelectedCards} selectable)";

            Console.WriteLine("  ┌────────────────────────────────────────────────────────┐");
            Console.WriteLine($"  │ Selected: {selectedLabel,-45}");
            Console.WriteLine($"  │ Combo: {CurrentEvaluation,-42}");
            Console.WriteLine($"  │ Base: {BaseScore.chips} chips x {BaseScore.mult} mult");
            Console.WriteLine($"  │ Predicted Score: {PredictedScore}🎯{"",-27}");
            Console.WriteLine("  └────────────────────────────────────────────────────────┘\n");

            if (LastScoreBreakdown != null)
            {
                Console.WriteLine($"  Last Hand: {LastScoreBreakdown.FinalScore} pts ({LastScoreBreakdown.TotalChips} chips × {LastScoreBreakdown.TotalMultiplier} mult)");
            }

            if (!string.IsNullOrEmpty(StatusMessage))
            {
                Console.WriteLine($"  {StatusMessage}");
            }

            Console.WriteLine("\n  [s] Select cards (1..5) | [p] Play hand | [d] Discard | [q] Quit round");
        }

        // Reads keyboard input and dispatches corresponding ViewModel actions
        public void HandleUserInput()
        {
            if (IsGameOver)
            {
                Console.ReadLine();
                return;
            }

            if (_roundFinished && IsRoundWon)
            {
                Console.Write("\n  Choice (n): ");
                string nextChoice = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
                if (nextChoice == "n")
                {
                    NextRound();
                }
                return;
            }

            if (!_isHandActive)
            {
                Console.Write("\n  Choice: ");
                string raw = (Console.ReadLine() ?? string.Empty).Trim().ToLower();

                if (raw == "s")
                {
                    BeginRoundPlay();
                    return;
                }

                if (int.TryParse(raw, out int itemIndex))
                {
                    BuyShopItem(itemIndex);
                }
                return;
            }

            Console.Write("\n  Choice (s/p/d/q): ");
            string input = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
            string choice = input switch
            {
                "ы" => "s",
                "з" => "p",
                "в" => "d",
                "й" => "q",
                _ => input
            };

            switch (choice)
            {
                case "s":
                    Console.Write($"  Card numbers to play (1..{CurrentHand.Count}, max {MaxSelectedCards}, empty to clear): ");
                    string selectInput = Console.ReadLine() ?? string.Empty;
                    SelectCards(selectInput);
                    break;

                case "p":
                    PlayHand();
                    break;

                case "d":
                    Console.Write("  Card numbers to discard (1 2 3): ");
                    string discardInput = Console.ReadLine() ?? string.Empty;
                    DiscardCards(discardInput);
                    break;

                case "q":
                    QuitRound();
                    break;
            }
        }

        // User actions exposed as ViewModel methods
        public void StartRound()
        {
            _roundFinished = false;
            IsRoundWon = false;
            _isHandActive = false;
            SelectedCardIndices.Clear();
            ComboHandIndices.Clear();
            LastScoreBreakdown = null;
            StatusMessage = string.Empty;
            ShopItems = _shop.GetRandomShop(3);
            RetrieveData();
        }

        public void BuyShopItem(int oneBasedIndex)
        {
            if (oneBasedIndex < 1 || oneBasedIndex > ShopItems.Count)
            {
                StatusMessage = "❌ Invalid item selection.";
                return;
            }

            Enhancement selected = ShopItems[oneBasedIndex - 1];
            if (_model.Money < selected.Cost)
            {
                StatusMessage = "❌ Not enough money!";
                return;
            }

            _model.BuyEnhancement(selected);
            ShopItems.Remove(selected);

            List<Enhancement> replacement = _shop.GetRandomShop(1);
            if (replacement.Count > 0)
            {
                ShopItems.Add(replacement[0]);
            }

            StatusMessage = $"✅ Bought {selected.Name}!";
            RetrieveData();
        }

        public void BeginRoundPlay()
        {
            _model.ResetForNewRound();
            HandNumber = 1;
            _roundFinished = false;
            IsRoundWon = false;
            _isHandActive = true;
            SelectedCardIndices.Clear();
            ComboHandIndices.Clear();
            LastScoreBreakdown = null;
            StatusMessage = string.Empty;
            DealHand();
            RetrieveData();
        }

        public void DealHand()
        {
            _deck.Reset();
            CurrentHand = new List<ICard>(GameConstants.HAND_SIZE);
            for (int i = 0; i < GameConstants.HAND_SIZE; i++)
            {
                CurrentHand.Add(_deck.Draw());
            }

            SelectedCardIndices.Clear();
            ComboHandIndices.Clear();
            DiscardsLeft = GameConstants.DISCARDS_PER_HAND;
            RetrieveData();
        }

        // Selects up to 5 cards (1-based indices separated by spaces/commas) to play; empty input clears selection
        public void SelectCards(string selectionInput)
        {
            if (string.IsNullOrWhiteSpace(selectionInput))
            {
                SelectedCardIndices.Clear();
                StatusMessage = "✅ Selection cleared (evaluating full hand).";
                RetrieveData();
                return;
            }

            List<int> parsed = ParseIndices(selectionInput, CurrentHand.Count);
            if (parsed.Count == 0)
            {
                StatusMessage = "❌ No valid card numbers selected.";
                return;
            }

            if (parsed.Count > MaxSelectedCards)
            {
                StatusMessage = $"❌ You can select at most {MaxSelectedCards} cards.";
                return;
            }

            SelectedCardIndices = parsed;
            string chosenNums = string.Join(", ", SelectedCardIndices.Select(i => i + 1));
            StatusMessage = $"✅ Selected {SelectedCardIndices.Count} card(s): {chosenNums}.";
            RetrieveData();
        }

        public void DiscardCards(string discardInput)
        {
            if (DiscardsLeft <= 0)
            {
                StatusMessage = "❌ No discards left!";
                return;
            }

            List<int> indices = ParseIndices(discardInput, CurrentHand.Count);
            if (indices.Count == 0)
            {
                StatusMessage = "❌ No valid card numbers selected.";
                return;
            }

            foreach (int idx in indices)
            {
                if (idx >= 0 && idx < CurrentHand.Count)
                {
                    CurrentHand[idx] = _deck.Draw();
                }
            }

            SelectedCardIndices.Clear();
            DiscardsLeft--;
            StatusMessage = $"✅ Discarded {indices.Count} card(s).";
            RetrieveData();
        }

        public void PlayHand()
        {
            RetrieveData();
            if (CurrentEvaluation == null)
                return;

            List<ICard> activeCards = GetActiveCardsForPlay();
            UI.ScoreBreakdown breakdown = CalculateBreakdown(CurrentEvaluation, BaseScore, activeCards);
            LastScoreBreakdown = breakdown;

            _model.Score += breakdown.FinalScore;
            _model.HandsLeft--;
            HandNumber++;
            SelectedCardIndices.Clear();

            if (_model.Score >= _model.GetTargetScore())
            {
                IsRoundWon = true;
                _roundFinished = true;
                _isHandActive = false;
                StatusMessage = "✅ ROUND WON!";
            }
            else if (_model.HandsLeft <= 0)
            {
                IsRoundWon = false;
                _roundFinished = true;
                _isHandActive = false;
            }
            else
            {
                DealHand();
            }

            RetrieveData();
        }

        public void QuitRound()
        {
            _model.HandsLeft = 0;
            SelectedCardIndices.Clear();
            ComboHandIndices.Clear();
            IsRoundWon = false;
            _roundFinished = true;
            _isHandActive = false;
            RetrieveData();
        }

        public void NextRound()
        {
            if (IsRoundWon)
            {
                _model.Money += GameConstants.ROUND_COMPLETION_MONEY;
                _model.CurrentRound++;
            }

            RetrieveData();

            if (!IsGameOver)
            {
                StartRound();
            }
        }

        // Calculates score breakdown using each combo card's Score (Points and Multiplier)
        private UI.ScoreBreakdown CalculateBreakdown(HandEvaluation eval, (int chips, int mult) baseScore, List<ICard> cards)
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

            int handBonusChips = _model.HandChipsBonus.TryGetValue(eval.Rank, out int hChips) ? hChips : 0;
            int multBonus = _model.HandMultiplierBonus.TryGetValue(eval.Rank, out int mBonus) ? mBonus : 0;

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

        private static List<int> ParseIndices(string input, int maxCount)
        {
            List<int> indices = new();
            if (string.IsNullOrWhiteSpace(input) || maxCount <= 0)
                return indices;

            foreach (string part in input.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (!int.TryParse(part, out int number) || number < 1 || number > maxCount)
                    continue;

                int index = number - 1;
                if (!indices.Contains(index))
                    indices.Add(index);
            }

            return indices;
        }

        private static void DrawHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("==========================================================");
            Console.WriteLine($"  {title}");
            Console.WriteLine("==========================================================");
            Console.ResetColor();
        }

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

                // Use distinct border style and color per card role
                string borderTop = isSelected ? "╔═══════╗ " : isInCombo ? "╭───────╮ " : "┌───────┐ ";
                string borderMid = isSelected ? "║" : isInCombo ? "│" : "│";
                string borderBot = isSelected ? "╚═══════╝ " : isInCombo ? "╰───────╯ " : "└───────┘ ";

                ConsoleColor cardColor = (isSelected && isInCombo)
                    ? ConsoleColor.Green
                    : isSelected
                        ? ConsoleColor.Yellow
                        : isInCombo
                            ? ConsoleColor.Cyan
                            : card switch
                            {
                                BonusCard => ConsoleColor.DarkYellow,
                                MultCard => ConsoleColor.Magenta,
                                WildCard => ConsoleColor.DarkRed,
                                GlassCard => ConsoleColor.DarkCyan,
                                _ => ConsoleColor.Gray
                            };

                string badge = card switch
                {
                    BonusCard => $"+{BonusCard.BonusPoints}",
                    MultCard => $"+{MultCard.MultiplierFactor - 1}m",
                    GlassCard => $"×{GlassCard.ComboMultiplierFactor}",
                    WildCard => "",
                    _ => string.Empty
                };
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
                    ConsoleColor color = (ConsoleColor)int.Parse(segment[..sep]);
                    string text = segment[(sep + 1)..];
                    Console.ForegroundColor = color;
                    Console.Write(text);
                }
                Console.ResetColor();
                Console.WriteLine();
            }

            // Slot numbers line
            Console.Write("  ");
            for (int i = 0; i < hand.Count; i++)
            {
                Console.Write($"   [{i + 1}]    ");
            }
            Console.WriteLine();

            // Role markers line: [SEL+CMB], [SEL], or [CMB]
            bool anyMarker = selectedIndices.Count > 0 || comboIndices.Count > 0;
            if (anyMarker)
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

            // Chip values line
            string chipsLine = hand
                .Select(t => $"({t.GetChipValue()}🔵)")
                .Aggregate("  ", (current, chipVal) => current + $"{chipVal.PadLeft(6),-9} ");
            Console.WriteLine(chipsLine);
            Console.WriteLine("  Legend: Yellow/[SEL] = Selected | Cyan/[CMB] = In Combo | Green/[SEL+CMB] = Both");
            Console.WriteLine("          DarkYellow/+10 = Bonus card | Magenta/+1m = +1 mult in combo\n");
        }
    }
}