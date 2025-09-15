namespace GenericPairDemo.LibraryClass
{
    public class Pair<T>
    {
        // Properties
        public T First { get; private set; }
        public T Second { get; private set; }

        // Constructor
        public Pair(T first, T second)
        {
            First = first;
            Second = second;
        }

        // Swap method
        public void Swap()
        {
            T temp = First;
            First = Second;
            Second = temp;
        }

        // ToString method
        public override string ToString()
        {
            return $"{First?.ToString()} , {Second?.ToString()}";
        }
    }
}
