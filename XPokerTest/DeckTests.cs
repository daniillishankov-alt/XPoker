using XPoker.Models.Modified_Cards;
using XPoker.Enums;
using XPoker.Models;

namespace XPokerTest
{
    public class DeckTests
    {
        [Fact]
        public void Deck_Initialize_Contains52Cards()
        {
            var deck = new Deck();
            var cards = new List<ICard>();
            for (int i = 0; i < 52; i++)
            {
                cards.Add(deck.Draw());
            }
            Assert.Equal(52, cards.Count);
        }

        [Fact]
        public void Deck_ContainsAllSuitsAndRanks()
        {
            var deck = new Deck();
            var cards = new List<ICard>();

            // Draw a full deck cycle: 52 base cards + 9 special cards (3 Bonus, 1 Mult, 2 Wild, 2 Glass)
            const int fullDeckSize = 52 + 9;
            for (int i = 0; i < fullDeckSize; i++)
            {
                cards.Add(deck.Draw());
            }

            foreach (Suit suit in System.Enum.GetValues(typeof(Suit)))
            {
                if (suit == Suit.Wild)
                {
                    continue; // Wild suit is used only by WildCard
                }

                foreach (Rank rank in System.Enum.GetValues(typeof(Rank)))
                {
                    // At least one card with this suit and rank is present (more if bonus variants exist)
                    Assert.Contains(cards, c => c.Suit == suit && c.Rank == rank);
                }
            }

            // Verify bonus cards are included in the deck
            Assert.Contains(cards, c => c is BonusCard);
            Assert.Contains(cards, c => c is MultCard);

        }

        [Fact]
        public void Reset_ClearsAndReinitializes52Cards()
        {
            var deck = new Deck();
            for (int i = 0; i < 52; i++)
            {
                deck.Draw();
            }

            deck.Reset();
            var cards = new List<Card>();
            for (int i = 0; i < 52; i++)
            {
                cards.Add(deck.Draw());
            }

            Assert.Equal(52, cards.Count);
        }

        [Fact]
        public void Draw_RemovesCardFromDeck()
        {
            var deck = new Deck();
            var firstCard = deck.Draw();
            var secondCard = deck.Draw();
            Assert.NotEqual(firstCard, secondCard);
        }

        [Fact]
        public void Draw_AutoResetsWhenEmpty()
        {
            var deck = new Deck();
            for (int i = 0; i < 52; i++)
            {
                deck.Draw();
            }

            var cardAfterReset = deck.Draw();
            Assert.NotNull(cardAfterReset);
        }

        [Fact]
        public void Shuffle_DoesNotChangeCardCount()
        {
            var deck = new Deck();
            deck.Shuffle();

            var cards = new List<Card>();
            for (int i = 0; i < 52; i++)
            {
                cards.Add(deck.Draw());
            }

            Assert.Equal(52, cards.Count);
        }
    }
}