using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class Goto
    {
        static void Main(string[] args)
        {
            int number = 1;
        start:
            Console.WriteLine(number);
            number++;

            if (number <= 5)
            { 
                goto start; //transfers program execution directly to another labeled statement.
            }
        }

    }
}
