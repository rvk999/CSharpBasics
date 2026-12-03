using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class ConditionlLoop
    {
        static void Main(string[] args)
        {
            int i = 0;
            while (i < 5) // while loop
            {
                Console.WriteLine("While Loop: " + i);
                i++;
            }
            for (int j = 0; j < 5; j++) // for loop
            {
                Console.WriteLine("For Loop: " + j);
            }
            int k = 0;
            do // do-while loop
            {
                Console.WriteLine("Do-While Loop: " + k);
                k++;
            } while (k < 5);
            Console.ReadKey();

            
            int[] arr= new int[] {1,2,3,4,5,6,7,8,9};
            foreach(var items in arr)   //foreach access the values from array or collections.
            {
                Console.WriteLine(items);
            }
        }
    }
}
