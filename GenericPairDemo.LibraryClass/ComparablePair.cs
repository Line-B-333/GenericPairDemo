using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericPairDemo.LibraryClass
{
    public class ComparablePair<T> where T : IComparable<T>
    {
        public T First { get; private set; }
        public T Second { get; private set; }

        public ComparablePair(T first, T second)
        {
            First = first;
            Second = second;
        }

        public void Sort()
        {
            if (First.CompareTo(Second) < 0)
            {
                // Swap so that First is the bigger one
                T temp = First;
                First = Second;
                Second = temp;
            }
        }

        public override string ToString()
        {
            return $"{First?.ToString()} , {Second?.ToString()}";
        }
    }

}
