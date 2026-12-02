using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class NullableValueType
    {
        static void Main(string[] args)
        {
            int? nullableInt = null; // nullable value type
            Console.WriteLine("Nullable int: " + nullableInt);
            nullableInt = 10; // assigning a value to the nullable int
            Console.WriteLine("Nullable int after assignment: " + nullableInt);
            if (nullableInt.HasValue) // checking if the nullable int has a value
            {
                Console.WriteLine("The value of nullable int is: " + nullableInt.Value);
            }
            else
            {
                Console.WriteLine("The nullable int does not have a value." + nullableInt.GetValueOrDefault());
            }
            Console.ReadKey();
        }
    }
}
