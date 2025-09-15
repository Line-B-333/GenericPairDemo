using GenericPairDemo.LibraryClass;

namespace GenericPairDemo.AppConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Test with integers
            var pairInt = new Pair<int>(1, 10);
            Console.WriteLine("Original: " + pairInt);
            pairInt.Swap();
            Console.WriteLine("After Swap: " + pairInt);

            // Test with strings
            var pairString = new Pair<string>("Hello", "World");
            Console.WriteLine("Original: " + pairString);
            pairString.Swap();
            Console.WriteLine("After Swap: " + pairString);

            //Console App test for comparablePair
            var pairComparable = new ComparablePair<int>(5, 20);
            Console.WriteLine("Before Sort: " + pairComparable);
            pairComparable.Sort();
            Console.WriteLine("After Sort: " + pairComparable);

            var pairComparableStrings = new ComparablePair<string>("Apple", "Orange");
            Console.WriteLine("Before Sort: " + pairComparableStrings);
            pairComparableStrings.Sort();
            Console.WriteLine("After Sort: " + pairComparableStrings);

            //Console App test for OddPair 
            var oddPair = new OddPair<int, string>(42, "Answer");
            Console.WriteLine("OddPair: " + oddPair);

            var oddPair2 = new OddPair<string, double>("Price", 9.99);
            Console.WriteLine("OddPair: " + oddPair2);
        }
    }
}
