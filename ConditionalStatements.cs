using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class ConditionalStatements
    {
        static void Main(string[] args)
        {
            int number = 10;
            // if statement
            if (number > 0)
            {
                Console.WriteLine("The number is positive.");
            }
            // if-else statement
            if (number % 2 == 0)
            {
                Console.WriteLine("The number is even.");
            }
            else
            {
                Console.WriteLine("The number is odd.");
            }
            // if-else-if ladder
            if (number < 0)
            {
                Console.WriteLine("The number is negative.");
            }
            else if (number == 0)
            {
                Console.WriteLine("The number is zero.");
            }
            else
            {
                Console.WriteLine("The number is positive.");
            }
            // switch statement
            switch (number)
            {
                case 1:
                    Console.WriteLine("The number is one.");
                    break;
                case 2:
                    Console.WriteLine("The number is two.");
                    break;
                default:
                    Console.WriteLine("The number is neither one nor two.");
                    break;
            }
        }
    }
}
