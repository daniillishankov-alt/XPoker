namespace XPoker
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

        public List<Card> CurrentHand { get; private set; } = new();
        public List<int> SelectedCardIndices { get; private set; } = new(); // 0-based indices of cards chosen for play (up to 5)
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
        private List<Card> GetActiveCardsForPlay()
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

            List<Card> activeCards = GetActiveCardsForPlay();
            if (activeCards.Count > 0)
            {
                HandEvaluation eval = HandEvaluator.Evaluate(activeCards);
                eval.CardsInCombo ??= new List<int>();
                CurrentEvaluation = eval;
                BaseScore = eval.GetBaseScore();
                PredictedScore = CalculateBreakdown(eval, BaseScore, activeCards).FinalScore;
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

            DrawCards(CurrentHand, SelectedCardIndices);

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
            LastScoreBreakdown = null;
            StatusMessage = string.Empty;
            DealHand();
            RetrieveData();
        }

        public void DealHand()
        {
            _deck.Reset();
            CurrentHand = new List<Card>(GameConstants.HAND_SIZE);
            for (int i = 0; i < GameConstants.HAND_SIZE; i++)
            {
                CurrentHand.Add(_deck.Draw());
            }

            SelectedCardIndices.Clear();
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

            List<Card> activeCards = GetActiveCardsForPlay();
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

        private UI.ScoreBreakdown CalculateBreakdown(HandEvaluation eval, (int chips, int mult) baseScore, List<Card> cards)
        {
            eval.CardsInCombo ??= new List<int>();

            int cardChips = eval.CardsInCombo
                .Where(idx => idx >= 0 && idx < cards.Count)
                .Sum(idx => cards[idx].GetChipValue());

            int handBonusChips = _model.HandChipsBonus.TryGetValue(eval.Rank, out int hChips) ? hChips : 0;
            int multBonus = _model.HandMultiplierBonus.TryGetValue(eval.Rank, out int mBonus) ? mBonus : 0;

            int totalChips = baseScore.chips + cardChips + handBonusChips;
            int totalMult = baseScore.mult + multBonus;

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

        private static void DrawCards(List<Card> hand, List<int> selectedIndices)
        {
            string line1 = "  ", line2 = "  ", line3 = "  ", line4 = "  ", line5 = "  ";

            foreach (Card card in hand)
            {
                string rank = card.GetRankStr();
                char suit = card.GetSuitChar();
                string padding = rank.Length == 1 ? " " : string.Empty;

                line1 += "┌───────┐ ";
                line2 += $"│ {rank}{padding}    │ ";
                line3 += $"│   {suit}   │ ";
                line4 += $"│    {padding}{rank} │ ";
                line5 += "└───────┘ ";
            }

            Console.WriteLine(line1);
            Console.WriteLine(line2);
            Console.WriteLine(line3);
            Console.WriteLine(line4);
            Console.WriteLine(line5);

            string indicesLine = "  ";
            string selectedLine = "  ";
            for (int i = 0; i < hand.Count; i++)
            {
                bool isSelected = selectedIndices.Contains(i);
                indicesLine += $"   [{i + 1}]    ";
                selectedLine += isSelected ? "   [SEL]   " : "           ";
            }
            Console.WriteLine(indicesLine);
            if (selectedIndices.Count > 0)
            {
                Console.WriteLine(selectedLine);
            }

            string chipsLine = hand
                .Select(t => $"({t.GetChipValue()}🔵)")
                .Aggregate("  ", (current, chipVal) => current + $"{chipVal.PadLeft(6),-9} ");
            Console.WriteLine(chipsLine + "\n");
        }
    }
}