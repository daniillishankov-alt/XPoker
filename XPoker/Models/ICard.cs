using XPoker.Enums;

namespace XPoker.Models
{

    // Interface for all card types so evaluator/deck/hand do not depend on concrete card implementations
    public interface ICard
    {
        Suit Suit { get; set; }
        Rank Rank { get; set; }
        int ChipValue { get; set; }

        bool IsMatch(ICard other);
        int GetChipValue();
        string GetRankStr();
        char GetSuitChar();
        Score GetScore();

    }
    
}