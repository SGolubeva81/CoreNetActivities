using System;
using CSharp.Activity.Profile;
using CSharp.Activity.Datastore;

namespace CSharp.Activity.CardGame
{
    public class CardPlayer : PlayerProfile
    {
        // Fields
        private ArrayStore<ICard> hand;
        private int maxSize;

        // Constructor
        public CardPlayer(string name, char gender, DateTime birthDate, int maxSize)
            : base(name, gender, birthDate)
        {
            this.hand = new ArrayStore<ICard>(maxSize);
            this.maxSize = maxSize;
        }

        // Properties
        public int CardCount { get { return hand.Count; } }

        public int MaxSize { get { return maxSize; } }

        // Methods
        public bool AddCard(ICard card)
        {
            if (card == null) throw new ArgumentNullException();
            if (hand.IsFull()) return false;
            hand.Add(card);
            return true;
        }

        public bool RemoveCard(ICard card)
        {
            if (card == null) throw new ArgumentNullException();

            if (!hand.Contains(card)) return false;

            hand.Remove(card);
            return true;
        }

        public bool IsFull()
        {
           return hand.IsFull();
        }

        public ICard GetCard(int index)
        {
            return hand[index];
        }
    }
}
