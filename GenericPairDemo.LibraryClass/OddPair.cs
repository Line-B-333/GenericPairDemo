using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericPairDemo.LibraryClass
{
    public class OddPair<T, U>
    {
        public T First { get; private set; }
        public U Second { get; private set; }

        public OddPair(T first, U second)
        {
            First = first;
            Second = second;
        }

        public override string ToString()
        {
            return $"{First?.ToString()} , {Second?.ToString()}";
        }
    }
}
