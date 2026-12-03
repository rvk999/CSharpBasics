using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class Continue
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 10; i++)
            {
                if (i == 5)
                {
                    //skips the remaining code in the current iteration and proceeds to the next iteration of the loop.
                    continue;  //The loop continues with i = 6.
                }

                Console.WriteLine(i);
            }
        }
    }
}
