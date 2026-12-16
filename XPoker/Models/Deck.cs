using XPoker.Enums;
using XPoker.Models.Modified_Cards;

namespace XPoker.Models
{
    public class Deck
    {
        private readonly Queue<ICard> _cards = new();
        private static readonly Random _random = new();

        public Deck() => Reset();

        public void Reset()
        {
            _cards.Clear();
            var cardList = new List<ICard>();

            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                if (suit == Suit.Wild)
                {
                    continue;
                }

                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    cardList.Add(new Card(suit, rank));
                }
            }

            // Add bonus cards to the deck so special card scoring can be tested in play
            cardList.Add(new BonusCard(Suit.Clubs, Rank.Five));
            cardList.Add(new BonusCard(Suit.Hearts, Rank.Ace));
            cardList.Add(new BonusCard(Suit.Spades, Rank.Nine));    

            // Multiplier card gives +1 multiplier when it is part of the played combo
            cardList.Add(new MultCard(Suit.Diamonds, Rank.Queen));

            // Wild card has the Wild suit and fits any suit in flush combos
            cardList.Add(new WildCard(Rank.Six));
            cardList.Add(new WildCard(Rank.Seven));

            // Glass card has a 20% chance to double a combo multiplier when it is part of the played combo
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Ace));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));
            cardList.Add(new GlassCard(Suit.Clubs, Rank.Two));


            Shuffle(cardList);
            foreach (var card in cardList)
            {
                _cards.Enqueue(card);
            }
        }

        public void Shuffle()
        {
            var cardList = new List<ICard>(_cards);
            _cards.Clear();
            Shuffle(cardList);
            foreach (var card in cardList)
            {
                _cards.Enqueue(card);
            }
        }

        private void Shuffle(List<ICard> cards)
        {
            int n = cards.Count;
            while (n > 1)
            {
                n--;
                int k = _random.Next(n + 1);
                (cards[k], cards[n]) = (cards[n], cards[k]);
            }
        }

        public Card Draw()
        {
            if (_cards.Count == 0) Reset();
            return (Card)_cards.Dequeue();
        }
    }
}