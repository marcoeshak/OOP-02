using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace OOP_02
{
    // Cannot be instantiated(no new keyword) 
    // Can only contain static members
    // Cannot be inherited
    // Perfect for utility/helper classes
    internal class Counter
    {
        private static int _count = 0;
        public static void Increment() => _count++; // Error: Cannot access non-static field '_count' in a static method
        public static void Decrement() => _count--;
        public static void Reset() => _count = 0;
        public static int GetCount() => _count;

    }
}
