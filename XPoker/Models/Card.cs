using XPoker.Enums;

namespace XPoker.Models
{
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
}
