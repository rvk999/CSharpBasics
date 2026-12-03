using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class JaggedArray
    {
        static void Main(string[] args)
        {

            // Declare and initialize jagged array
            int[][] arr1 = new int[4][];

            arr1[0] = new int[] { 10, 20, 30, 40 };
            arr1[1] = new int[] { 50, 60, 70, 80, 90 };
            arr1[2] = new int[] { 1, 2, 3, 4, 5, 6 };
            arr1[3] = new int[] { 11, 12, 13, 14, 15, 16, 17, 18 };

            // Loop through each inner array
            for (int i = 0; i < arr1.Length; i++)
            {
                // Loop through the current array's elements
                for (int j = 0; j < arr1[i].Length; j++)
                {
                    Console.Write(arr1[i][j] + " "); // access jagged array values
                }

                Console.WriteLine();
            }
            // Create a jagged array containing 4 inner arrays
            int[][] arr = new int[4][];

            // Initialize each inner array with a different size
            arr[0] = new int[4]; // 4 elements
            arr[1] = new int[5]; // 5 elements
            arr[2] = new int[6]; // 6 elements
            arr[3] = new int[8]; // 8 elements

            //access jagged array values
            // Outer loop: Iterate through the 4 inner arrays
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                // Inner loop: Iterate through each inner array
                for (int j = 0; j < arr[i].GetLength(0); j++)
                {
                    // Print each element on the same line
                    Console.Write(arr[i][j] + " ");
                }

                // Move to the next line after each inner array
                Console.WriteLine();
            }
            //assign jagged array values

            for(int i = 0;i < arr.Length; i++)
            {
                for(int j = 0; j < arr[i].Length; j++)
                {
                    Console.Write(arr[i][j] = j + 1);
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n");
            // access jagaed array values using foreach loop
            foreach(int[] x in arr1)
            {
                foreach(int number in x)
                {  Console.Write(number); }
                Console.WriteLine();
            }


            // implictly types  jaggaed array with declaration and initialization
            var arr2 = new []
            {
                  new int[] {1,2,3,4,5 },
                  new int[] {2,3,4,6 },
                  new int[] {3,4,5,6,7 }
            };

            //access jagaed array values using foreach in forloop
            for (int i = 0; i < arr2.Length; i++)
            {

                foreach (int x in arr2[i])
                {
                    Console.Write(x+"");
                
                }
                Console.WriteLine();
            }
        }
    }
}
