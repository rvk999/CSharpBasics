using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class Arrays
    {
        static void Main(string[] args)
        {
            int[] numbers = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, };

            // int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, };

            // int[] numbers = new int[5];
            // int[] numbers;
            // numbers = new int[5];
            //accessing array element using for loop
            for (int i = 0; i < numbers.Length; i++) { 
            
               Console.WriteLine(numbers[i]);  //Displaying Array Elements Using a for Loop
            }
            Console.WriteLine();

            //assign values to Array using for loop
            int x = 0;
            for (int i = 0; i <= 6; i++)
            {
                x += 10;
                numbers[i] = x;
            } 
            foreach (int i in numbers) { Console.WriteLine(i + ""); }
            Console.ReadLine();
        }
    }
}
