using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class Switchexpression
    {
        static void Main(string[] args)
        {
            int number = 2;
            string result = number switch // switch expression
            {
                1 => "One",  // case 1
                2 => "Two",
                3 => "Three",
                _ => "Other" // default case
            };
            Console.WriteLine(result); // Output: Two
        }
    }
}
