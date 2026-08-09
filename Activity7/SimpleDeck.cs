using CSharp.Activity.Datastore;

namespace CSharp.Activity.CardGame
{
    public class SimpleDeck : CardDeck
    {
        private SimpleCard[] simpleCards;

        public SimpleCard[] Cards
        {
            get
            {
                return simpleCards;
            }
        }

        public SimpleDeck() : base()
        {
        }

        public SimpleDeck(int number) : base(number)
        {
        }

        public override void InitializeDeck()
        {
            simpleCards = new SimpleCard[ArrayBase<ICard>.DEFAULT_SIZE];

            for (int i = 0; i < simpleCards.Length; i++)
            {
                simpleCards[i] = new SimpleCard();
                simpleCards[i].CardAttribute = i;
                PutCard(simpleCards[i]);
            }
        }

        public override string GetCardAttribute()
        {
            throw new NotImplementedException();
        }
    }
}