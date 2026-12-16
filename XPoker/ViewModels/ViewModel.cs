using XPoker.Enums;
using XPoker.Evaluation;
using XPoker.Models;



namespace XPoker.ViewModels
{
    public class ViewModel
    {
        public const int MaxSelectedCards = 5;

        private readonly GameSession _model;
        private readonly Shop _shop;
        private readonly Deck _deck;

        private bool _isHandActive;
        private bool _roundFinished;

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
        public bool IsHandActive => _isHandActive;
        public bool IsRoundFinished => _roundFinished;

        // Returns the cards currently targeted for evaluation/play (selected cards, or full hand if none selected)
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

            UpdateEvaluation();
        }

        private void UpdateEvaluation()
        {
            ComboHandIndices.Clear();
            List<ICard> activeCards = GetActiveCardsForPlay();
            if (activeCards.Count == 0)
            {
                CurrentEvaluation = null;
                BaseScore = (0, 0);
                PredictedScore = 0;
                return;
            }

            HandEvaluation eval = HandEvaluator.Evaluate(activeCards.OfType<Card>().ToList());
            eval.CardsInCombo ??= new List<int>();
            CurrentEvaluation = eval;
            BaseScore = eval.GetBaseScore();
            PredictedScore = CalculateBreakdown(eval, BaseScore, activeCards, isPrediction: true).FinalScore;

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

        private void ResetRoundState()
        {
            SelectedCardIndices.Clear();
            ComboHandIndices.Clear();
            LastScoreBreakdown = null;
            StatusMessage = string.Empty;
            _roundFinished = false;
            IsRoundWon = false;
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

        public void Render() => GameRenderer.Render(this);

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
                if (nextChoice == "n" || nextChoice == "т")
                {
                    NextRound();
                }
                return;
            }

            if (!_isHandActive)
            {
                Console.Write("\n  Choice: ");
                string raw = (Console.ReadLine() ?? string.Empty).Trim().ToLower();

                if (raw == "s" || raw == "ы")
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
                    SelectCards(Console.ReadLine() ?? string.Empty);
                    break;

                case "p":
                    PlayHand();
                    break;

                case "d":
                    Console.Write("  Card numbers to discard (1 2 3): ");
                    DiscardCards(Console.ReadLine() ?? string.Empty);
                    break;

                case "q":
                    QuitRound();
                    break;
            }
        }

        // User actions exposed as ViewModel methods
        public void StartRound()
        {
            ResetRoundState();
            _isHandActive = false;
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
            ResetRoundState();
            _isHandActive = true;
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

            List<int> parsed = InputParser.ParseIndices(selectionInput, CurrentHand.Count);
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

            List<int> indices = InputParser.ParseIndices(discardInput, CurrentHand.Count);
            if (indices.Count == 0)
            {
                StatusMessage = "❌ No valid card numbers selected.";
                return;
            }

            foreach (int idx in indices)
            {
                CurrentHand[idx] = _deck.Draw();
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

        private UI.ScoreBreakdown CalculateBreakdown(HandEvaluation eval, (int chips, int mult) baseScore, List<ICard> cards, bool isPrediction = false)
        => ScoreCalculator.Calculate(_model, eval, baseScore, cards, isPrediction);
    }
}
