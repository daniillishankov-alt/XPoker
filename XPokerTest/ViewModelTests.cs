using XPoker.Evaluation;
using System.Reflection;
using XPoker;
using XPoker.Enums;
using XPoker.Models;
using XPoker.ViewModels;

namespace XPokerTest
{
    public class ViewModelTests
    {
        private static void SetPrivateProperty<T>(object target, string propertyName, T value)
        {
            PropertyInfo? prop = target.GetType().GetProperty(
                propertyName,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.NotNull(prop);
            prop!.SetValue(target, value);
        }

        private static Card MakeCard(int chipValue)
        {
            // Uses a minimal ICard instance or reflection if ICard has internal/private constructors
            Type cardType = typeof(Card);
            Card? card = Activator.CreateInstance(cardType, nonPublic: true) as Card;
            Assert.NotNull(card);

            foreach (string propName in new[] { "ChipValue", "Chips", "Value", "Rank" })
            {
                PropertyInfo? p = cardType.GetProperty(propName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (p != null && p.CanWrite && p.PropertyType == typeof(int))
                {
                    p.SetValue(card, chipValue);
                    break;
                }
            }

            return card!;
        }

        [Fact]
        public void RetrieveData_CopiesModelStateAndCalculatesScoreNeeded()
        {
            // Arrange
            GameSession session = new()
            {
                CurrentRound = 2,
                Score = 250,
                HandsLeft = 3,
                Money = 140,
                AppliedEnhancements = new List<string> { "Lucky Ace", "Double Mult" }
            };

            ViewModel vm = new(session);

            // Act
            vm.RetrieveData();

            // Assert
            Assert.Equal(2, vm.CurrentRound);
            Assert.Equal(session.GetTargetScore(), vm.TargetScore);
            Assert.Equal(250, vm.Score);
            Assert.Equal(Math.Max(0, session.GetTargetScore() - 250), vm.ScoreNeeded);
            Assert.Equal(3, vm.HandsLeft);
            Assert.Equal(140, vm.Money);
            Assert.Equal("Lucky Ace, Double Mult", vm.AppliedEnhancementsText);
            Assert.False(vm.IsGameOver);
            Assert.False(vm.IsGameWon);
        }

        [Fact]
        public void RetrieveData_SetsIsGameWonAndIsGameOver_WhenRoundExceedsMaxRounds()
        {
            // Arrange
            GameSession session = new()
            {
                CurrentRound = GameConstants.MAX_ROUNDS + 1
            };
            ViewModel vm = new(session);

            // Act
            vm.RetrieveData();

            // Assert
            Assert.True(vm.IsGameWon);
            Assert.True(vm.IsGameOver);
        }

        [Fact]
        public void StartRound_InitializesShopAndResetsRoundFlags()
        {
            // Arrange
            GameSession session = new() { CurrentRound = 1, Money = 100 };
            ViewModel vm = new(session);

            // Act
            vm.StartRound();

            // Assert
            Assert.False(vm.IsRoundWon);
            Assert.False(vm.IsGameOver);
            Assert.NotEmpty(vm.ShopItems);
            Assert.Equal(3, vm.ShopItems.Count);
            Assert.Null(vm.LastScoreBreakdown);
            Assert.Equal(string.Empty, vm.StatusMessage);
        }

        [Fact]
        public void BuyShopItem_InsufficientMoney_DoesNotSpendMoneyAndSetsErrorMessage()
        {
            // Arrange
            GameSession session = new() { Money = 10 };
            ViewModel vm = new(session);
            vm.StartRound();

            Enhancement expensive = new()
            {
                Name = "Expensive Enhancement",
                Cost = 999,
                Type = EnhancementType.CardChips,
                Value = 50
            };
            SetPrivateProperty(vm, nameof(ViewModel.ShopItems), new List<Enhancement> { expensive });

            // Act
            vm.BuyShopItem(1);

            // Assert
            Assert.Equal(10, vm.Money);
            Assert.Contains("Not enough money", vm.StatusMessage);
        }

        [Fact]
        public void BuyShopItem_ValidPurchase_DeductsMoneyAndRefreshesData()
        {
            // Arrange
            GameSession session = new() { Money = 100 };
            ViewModel vm = new(session);
            vm.StartRound();

            Enhancement item = new()
            {
                Name = "Chip Booster",
                Cost = 40,
                Type = EnhancementType.CardChips,
                Value = 25
            };
            SetPrivateProperty(vm, nameof(ViewModel.ShopItems), new List<Enhancement> { item });

            // Act
            vm.BuyShopItem(1);

            // Assert
            Assert.Equal(60, vm.Money);
            Assert.Contains("Chip Booster", vm.AppliedEnhancementsText);
            Assert.Contains("Bought Chip Booster", vm.StatusMessage);
        }

        [Fact]
        public void BeginRoundPlay_ResetsSessionForRoundAndDealsHand()
        {
            // Arrange
            GameSession session = new()
            {
                CurrentRound = 1,
                Score = 200,
                HandsLeft = 1,
                Money = 100
            };
            ViewModel vm = new(session);

            // Act
            vm.BeginRoundPlay();

            // Assert
            Assert.Equal(1, vm.HandNumber);
            Assert.Equal(0, vm.Score);
            Assert.Equal(GameConstants.HANDS_PER_ROUND, vm.HandsLeft);
            Assert.Equal(GameConstants.DISCARDS_PER_HAND, vm.DiscardsLeft);
            Assert.Equal(100 + GameConstants.ROUND_BONUS, vm.Money);
            Assert.Equal(GameConstants.HAND_SIZE, vm.CurrentHand.Count);
            Assert.NotNull(vm.CurrentEvaluation);
        }

        [Fact]
        public void DiscardCards_ValidIndices_DecrementsDiscardsAndKeepsHandSize()
        {
            // Arrange
            GameSession session = new() { CurrentRound = 1, Money = 100 };
            ViewModel vm = new(session);
            vm.BeginRoundPlay();
            int initialDiscards = vm.DiscardsLeft;

            // Act
            vm.DiscardCards("1 3");

            // Assert
            Assert.Equal(initialDiscards - 1, vm.DiscardsLeft);
            Assert.Equal(GameConstants.HAND_SIZE, vm.CurrentHand.Count);
            Assert.Contains("Discarded 2", vm.StatusMessage);
        }

        [Fact]
        public void DiscardCards_WhenNoDiscardsLeft_DoesNotChangeDiscards()
        {
            // Arrange
            GameSession session = new() { CurrentRound = 1, Money = 100 };
            ViewModel vm = new(session);
            vm.BeginRoundPlay();
            SetPrivateProperty(vm, nameof(ViewModel.DiscardsLeft), 0);
            List<ICard> snapshot = vm.CurrentHand.ToList();

            // Act
            vm.DiscardCards("1");

            // Assert
            Assert.Equal(0, vm.DiscardsLeft);
            Assert.Equal(snapshot, vm.CurrentHand);
            Assert.Contains("No discards left", vm.StatusMessage);
        }

        [Fact]
        public void PlayHand_UpdatesScoreHandsLeftAndBreakdown()
        {
            // Arrange
            GameSession session = new() { CurrentRound = 1, Money = 100 };
            ViewModel vm = new(session);
            vm.BeginRoundPlay();
            int initialHands = vm.HandsLeft;

            // Act
            vm.PlayHand();

            // Assert
            Assert.NotNull(vm.LastScoreBreakdown);
            Assert.True(vm.LastScoreBreakdown!.FinalScore > 0);
            Assert.Equal(vm.LastScoreBreakdown.FinalScore, vm.Score);
            Assert.Equal(initialHands - 1, vm.HandsLeft);
            Assert.Equal(2, vm.HandNumber);
        }

        [Fact]
        public void PlayHand_ReachingTargetScore_MarksRoundWon()
        {
            // Arrange
            GameSession session = new() { CurrentRound = 1, Money = 100 };
            ViewModel vm = new(session);
            vm.BeginRoundPlay();
            int targetScore = vm.TargetScore;

            // Act - Play hands until target score is reached
            while (vm.HandsLeft > 0 && vm.Score < targetScore)
            {
                vm.PlayHand();
                if (vm.Score < targetScore && vm.HandsLeft > 0)
                {
                    vm.DealHand();
                }
            }

            // Assert
            Assert.True(vm.IsRoundWon);
            Assert.True(vm.Score >= vm.TargetScore);
        }

        [Fact]
        public void QuitRound_SetsHandsLeftToZeroAndEndsRound()
        {
            // Arrange
            GameSession session = new() { CurrentRound = 1, Money = 100 };
            ViewModel vm = new(session);
            vm.BeginRoundPlay();

            // Act
            vm.QuitRound();

            // Assert
            Assert.Equal(0, vm.HandsLeft);
            Assert.False(vm.IsRoundWon);
            Assert.True(vm.IsGameOver);
        }

        [Fact]
        public void NextRound_WhenRoundWon_AwardsMoneyAndAdvancesRound()
        {
            // Arrange
            GameSession session = new() { CurrentRound = 1, Money = 100 };
            ViewModel vm = new(session);
            vm.BeginRoundPlay();
            session.Score = session.GetTargetScore();
            vm.RetrieveData();
            SetPrivateProperty(vm, nameof(ViewModel.IsRoundWon), true);

            // Act
            vm.NextRound();

            // Assert
            Assert.Equal(2, vm.CurrentRound);
            Assert.Equal(100 + GameConstants.ROUND_BONUS + GameConstants.ROUND_COMPLETION_MONEY, vm.Money);
        }

        [Fact]
        public void SelectCards_ValidUpToFiveIndices_UpdatesSelectionAndRecalculatesPrediction()
        {
            // Arrange
            GameSession session = new() { CurrentRound = 1, Money = 100 };
            ViewModel vm = new(session);
            vm.BeginRoundPlay();

            // Act
            vm.SelectCards("1 3 5 7 8");

            // Assert
            Assert.Equal(new List<int> { 0, 2, 4, 6, 7 }, vm.SelectedCardIndices);
            Assert.Contains("Selected 5 card(s)", vm.StatusMessage);
            Assert.NotNull(vm.CurrentEvaluation);
            Assert.True(vm.PredictedScore > 0);
        }

        [Fact]
        public void SelectCards_MoreThanFiveCards_RejectsSelectionAndKeepsExisting()
        {
            // Arrange
            GameSession session = new() { CurrentRound = 1, Money = 100 };
            ViewModel vm = new(session);
            vm.BeginRoundPlay();
            vm.SelectCards("1 2");
            List<int> previousSelection = vm.SelectedCardIndices.ToList();

            // Act
            vm.SelectCards("1 2 3 4 5 6");

            // Assert
            Assert.Equal(previousSelection, vm.SelectedCardIndices);
            Assert.Contains($"at most {ViewModel.MaxSelectedCards}", vm.StatusMessage);
        }

        [Fact]
        public void SelectCards_EmptyInput_ClearsSelection()
        {
            // Arrange
            GameSession session = new() { CurrentRound = 1, Money = 100 };
            ViewModel vm = new(session);
            vm.BeginRoundPlay();
            vm.SelectCards("1 2 3");

            // Act
            vm.SelectCards("   ");

            // Assert
            Assert.Empty(vm.SelectedCardIndices);
            Assert.Contains("Selection cleared", vm.StatusMessage);
        }

        [Fact]
        public void PlayHand_WithSelectedCards_ScoresOnlySelectedSubsetAndClearsSelection()
        {
            // Arrange
            GameSession session = new() { CurrentRound = 1, Money = 100 };
            ViewModel vm = new(session);
            vm.BeginRoundPlay();

            List<ICard> twoCardSubset = vm.CurrentHand.Take(2).ToList();
            List<Card> evalCards = twoCardSubset.OfType<Card>().ToList();
            HandEvaluation expectedSubsetEval = HandEvaluator.Evaluate(evalCards);
            (int chips, int mult) expectedBase = expectedSubsetEval.GetBaseScore();

            int expectedCardChips = 0;
            int expectedCardMultBonus = 0;
            foreach (int i in expectedSubsetEval.CardsInCombo
                         .Where(idx => idx >= 0 && idx < twoCardSubset.Count)
                         .Distinct())
            {
                Score cardScore = twoCardSubset[i].GetScore();
                expectedCardChips += cardScore.Points;
                if (cardScore.Multiplier > 1)
                {
                    expectedCardMultBonus += cardScore.Multiplier - 1;
                }
            }

            int expectedTotalChips = expectedBase.chips + expectedCardChips;
            int expectedTotalMult = expectedBase.mult + expectedCardMultBonus;
            int expectedScore = expectedTotalChips * expectedTotalMult;

            vm.SelectCards("1 2");

            // Act
            vm.PlayHand();

            // Assert
            Assert.NotNull(vm.LastScoreBreakdown);
            Assert.Equal(expectedScore, vm.LastScoreBreakdown!.FinalScore);
            Assert.Equal(expectedScore, vm.Score);
            Assert.Empty(vm.SelectedCardIndices);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(4)]
        [InlineData(-1)]
        public void BuyShopItem_InvalidIndex_SetsErrorAndKeepsMoney(int index)
        {
            GameSession session = new() { Money = 100 };
            ViewModel vm = new(session);
            vm.StartRound();

            vm.BuyShopItem(index);

            Assert.Contains("Invalid item", vm.StatusMessage);
            Assert.Equal(100, vm.Money);
            Assert.Equal(3, vm.ShopItems.Count);
        }

        [Fact]
        public void DiscardCards_InvalidInput_DoesNotConsumeDiscard()
        {
            ViewModel vm = new(new GameSession { CurrentRound = 1, Money = 100 });
            vm.BeginRoundPlay();
            int discards = vm.DiscardsLeft;

            vm.DiscardCards("abc 99");

            Assert.Equal(discards, vm.DiscardsLeft);
            Assert.Contains("No valid card numbers", vm.StatusMessage);
        }

        [Fact]
        public void SelectCards_InvalidInput_KeepsSelectionAndSetsError()
        {
            ViewModel vm = new(new GameSession { CurrentRound = 1, Money = 100 });
            vm.BeginRoundPlay();
            vm.SelectCards("1 2");

            vm.SelectCards("x 99");

            Assert.Equal(new List<int> { 0, 1 }, vm.SelectedCardIndices);
            Assert.Contains("No valid card numbers", vm.StatusMessage);
        }

        [Fact]
        public void ComboHandIndices_AreWithinHandBounds()
        {
            ViewModel vm = new(new GameSession { CurrentRound = 1, Money = 100 });
            vm.BeginRoundPlay();

            Assert.All(vm.ComboHandIndices, i => Assert.InRange(i, 0, vm.CurrentHand.Count - 1));
        }

        [Fact]
        public void QuitRound_DeactivatesHand()
        {
            ViewModel vm = new(new GameSession { CurrentRound = 1, Money = 100 });
            vm.BeginRoundPlay();
            Assert.True(vm.IsHandActive);

            vm.QuitRound();

            Assert.False(vm.IsHandActive);
            Assert.True(vm.IsRoundFinished);
        }

        [Fact]
        public void NextRound_WhenRoundNotWon_DoesNotAdvanceRound()
        {
            ViewModel vm = new(new GameSession { CurrentRound = 1, Money = 100 });
            vm.BeginRoundPlay();
            vm.QuitRound();

            vm.NextRound();

            Assert.Equal(1, vm.CurrentRound);
            Assert.Equal(100 + GameConstants.ROUND_BONUS, vm.Money);
        }

    }
}