using CSharp.Activity.Datastore;

namespace CSharp.Activity.CardGame
{
    public abstract class CardDeck : ICard
    {
        private ArrayStack<ICard> cards;

        public abstract void InitializeDeck();


        public CardDeck()
        {
            cards = new ArrayStack<ICard>();
            InitializeDeck();
        }

        public CardDeck(int number)
        {
            cards = new ArrayStack<ICard>(number);
            InitializeDeck();
        }

        Random rnd = new Random();
        public ICard GetCard()
        {
            if (cards.IsEmpty())
            {
                return null;
            }

            int rndIndex = rnd.Next(0, cards.Count);

            ICard cardRnd = cards[rndIndex];
            cards.RemoveAt(rndIndex);
            return cardRnd;
        }

        public ICard GetCard(ICard card)
        {
            if (card == null)
            {
                throw new ArgumentNullException(nameof(card));
            }

            if (cards.IsEmpty())
            {
                return null;
            }

            int index = cards.IndexOf(card);

            if (index == ArrayBase<ICard>.NOT_IN_STRUCTURE)
            {
                return null;
            }

            ICard cardTmp = cards[index];

            cards.RemoveAt(index);

            return cardTmp;
        }

        public bool PutCard(ICard card)
        {
            if (card == null) { throw new ArgumentNullException(); }
            cards.Push(card);
            return true;
        }

        public int CardCount => cards.Count;

        public abstract string GetCardAttribute();
    }
}