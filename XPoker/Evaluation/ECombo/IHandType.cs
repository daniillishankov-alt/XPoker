using XPoker.Enums;
using XPoker.Models;

namespace XPoker.Evaluation.ECombo
{
    // Interface for poker hand types evaluated against played cards
    public interface IHandType
    {
        HandRank Rank { get; }
        string Name { get; }

        // Returns the base chips and multiplier for this hand type
        (int chips, int mult) GetBaseScore();

        // Returns true if the provided cards match this hand type
        bool IsMatch(IReadOnlyList<ICard> cards);

        // Filters and returns indices in the source card list that contribute to this hand type
        List<int> GetContributingCardIndices(IReadOnlyList<ICard> cards);
    }
}
