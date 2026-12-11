using XPoker.Enums;

namespace XPoker
{
    // Combines Points (chips) and Multiplier returned when a card scores
    public sealed class Score
    {
        public int Points { get; set; }
        public int Multiplier { get; set; }

        public Score(int points, int multiplier = 1)
        {
            Points = points;
            Multiplier = multiplier;
        }
    }

    // Interface for all card types so evaluator/deck/hand do not depend on concrete card implementations
    public interface ICard
    {
        Suit Suit { get; set; }
        Rank Rank { get; set; }
        int ChipValue { get; set; }

        int GetChipValue();
        string GetRankStr();
        char GetSuitChar();
        Score GetScore();

        // Wild cards match every suit when evaluating combos
        bool IsWild => false;
    }

    public class Card : ICard
    {
        private Suit _suit;
        private Rank _rank;
        private int _chipValue;

        public Card(Suit suit, Rank rank)
        {
            _suit = suit;
            _rank = rank;
            _chipValue = CalculateBaseChipValue(rank);
        }

        public Suit Suit
        {
            get => _suit;
            set => _suit = value;
        }

        public Rank Rank
        {
            get => _rank;
            set
            {
                _rank = value;
                _chipValue = CalculateBaseChipValue(value);
            }
        }

        public int ChipValue
        {
            get => _chipValue;
            set => _chipValue = value;
        }

        public virtual bool IsWild => false;

        public virtual int GetChipValue()
        {
            return ChipValue;
        }

        // Returns the Points and Multiplier contribution when this card is scored
        public virtual Score GetScore()
        {
            return new Score(GetChipValue(), 1);
        }

        public string GetRankStr()
        {
            return Rank switch
            {
                Rank.Ace => "A",
                Rank.King => "K",
                Rank.Queen => "Q",
                Rank.Jack => "J",
                Rank.Ten => "10",
                _ => ((int)Rank).ToString()
            };
        }

        public char GetSuitChar()
        {
            return Suit switch
            {
                Suit.Hearts => '♥',
                Suit.Diamonds => '♦',
                Suit.Clubs => '♣',
                Suit.Spades => '♠',
                Suit.Wild => '#',
                _ => '?'
            };
        }

        private static int CalculateBaseChipValue(Rank rank)
        {
            return rank switch
            {
                Rank.Ace => 11,
                Rank.King or Rank.Queen or Rank.Jack or Rank.Ten => 10,
                _ => (int)rank
            };
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Card other)
            {
                return false;
            }
            return Suit == other.Suit && Rank == other.Rank;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Suit, Rank);
        }
    }

    // Bonus card grants +10 extra points over the base card value when scored
    public sealed class BonusCard : Card
    {
        public const int BonusPoints = 10;

        public BonusCard(Suit suit, Rank rank) : base(suit, rank)
        {
        }

        public override int GetChipValue()
        {
            return base.GetChipValue() + BonusPoints;
        }

        public override Score GetScore()
        {
            return new Score(GetChipValue(), 1);
        }
    }

    // Glass card doubles the multiplier (2x) when scored
    public sealed class GlassCard : Card
    {
        public const int MultiplierFactor = 2;

        public GlassCard(Suit suit, Rank rank) : base(suit, rank)
        {
        }

        public override Score GetScore()
        {
            return new Score(GetChipValue(), MultiplierFactor);
        }
    }

    // Wild card counts as every suit when evaluating flushes
    public sealed class WildCard : Card
    {
        public WildCard(Suit suit, Rank rank) : base(suit, rank)
        {
        }

        public override bool IsWild => true;
    }
}