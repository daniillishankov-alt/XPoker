using XPoker.ViewModels;

namespace XPoker
{
    /// Game constants for easy configuration
    public static class GameConstants
    {
        public const int HAND_SIZE = 8;
        public const int DISCARDS_PER_HAND = 4;
        public const int HANDS_PER_ROUND = 5;
        public const int MAX_ROUNDS = 3;
        public const int ROUND_COMPLETION_MONEY = 50;
        public const int STARTING_MONEY = 100;
        public const int ROUND_BONUS = 25;
    }

    internal static class Program
    {
        private static void Main()
        {
            GameSession roundModel = new();
            ViewModel viewModel = new(roundModel);
            viewModel.Run();
        }
    }
}