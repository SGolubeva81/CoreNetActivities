namespace CSharp.Activity.Datastore
{
    public class ArrayStore<T> : AbstractArrayStore<T>
    {
        // contructors
        public ArrayStore() { }

        public ArrayStore(int size) : base(size) { }

        // public override int Add(T argToAdd)
        // Adds the object 'argToAdd' to the end of the structure on the condition that the structure inst full.
        // It returns the index if the add is successful or NOT_IN_STRUCTURE if the conditions for adding are not met.
        // If T is reference type, trying to add a null object to the structure should throw an ArgumentNullException.
        public override int Add(T argToAdd)
        {
            if (this.IsFull()) { 
                return NOT_IN_STRUCTURE;
            }

            if (argToAdd == null) {
                throw new ArgumentNullException();
            }

            this[Count] = argToAdd;
            Count++;
            return Count - 1;
        }

        // public override void RemoveAt(int removeObjectIndex)
        // Removes the object at the specifies index. Make sure to compress the array so that no holes remain in the
        // sreucture. If the index is ot of range [0..Count) the method should throw an ArgumentOutOfRangeException.
        public override void RemoveAt(int removeObjectIndex)
        {
            if (removeObjectIndex < 0 || removeObjectIndex >= Count) {
                throw new ArgumentOutOfRangeException();
            }

            for (int i = removeObjectIndex; i < Count - 1; i++)
            {
                this[i] = this[i + 1];
            }
            this[Count - 1] = default(T);
            Count--;

        }

        // public override void Remove(T argToRemove)
        // Removes the object that is equal to 'argToRemove' from the structure. Make sure to compress the data inside
        // so that there are no holes in the array after successful remove. You can make use of the indexOf method
        // and/or the overrided method RmoveAt(). Throw an InvalidOperationException if removal is not possible.
        // Throw an ArgumentNullException if a null is passed and T is a reference type.
        public override void Remove(T argToRemove)
        {
            if (argToRemove == null) { 
                throw new ArgumentNullException();
            }
            int index = IndexOf(argToRemove);
            if (index >= 0) { 
                RemoveAt(index);
            }
            else {
                throw new InvalidOperationException();
            }
        }

        // public override int Insert(T argToInsert, int indexToInsert)
        // This inserts the object argToInsert at the specified index. As with Add(T argToAdd) method, the structure
        // must not be full. Trying to add a null object should throw an ArgumentNullException, or if inserting with
        // an invalid index(outside range [O..Cont)) then should th row an ArgumentOutOfRangeException.Return index if
        // the insert is successful and NOT_IN_ STRUCTURE if the conditions for insertion are not met.
        public override int Insert(T argToInsert, int indexToInsert)
        {
            if (argToInsert == null)
            {
                throw new ArgumentNullException();
            }

            if (indexToInsert < 0 || indexToInsert > Count)
            {
                throw new ArgumentOutOfRangeException();
            }

            if (!this.IsFull())
            {
                for (int i = Count; i > indexToInsert; i--)
                {
                    this[i] = this[i - 1];
                }
                this[indexToInsert] = argToInsert;
                Count++;
                return indexToInsert;
            }
            return NOT_IN_STRUCTURE;
        }
    }
}
