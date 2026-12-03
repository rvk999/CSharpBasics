using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class Break
    {
        static void Main(string[] args)
        {


            // Loop from 1 to 10
            for (int i = 1; i <= 10; i++)
            {
                // Stop when i becomes 5
                if (i == 5)
                {
                    break; //immediately terminates the nearest enclosing loop
                }

                // Print the current number
                Console.WriteLine(i);
            }

            Console.WriteLine("Loop completed");
        }
    }
}
