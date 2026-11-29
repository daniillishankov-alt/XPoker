using System.Reflection;
using XPoker;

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
            // Uses a minimal Card instance or reflection if Card has internal/private constructors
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
            List<Card> snapshot = vm.CurrentHand.ToList();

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

            // Act
            vm.PlayHand();
            int firstHandScore = vm.Score;
            session.Score = session.GetTargetScore() - firstHandScore;

            // Deal and play another hand so score >= target
            vm.DealHand();
            vm.PlayHand();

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
    }
}