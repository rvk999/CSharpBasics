using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class ArraysTwo
    {
        static void Main(string[] args)
        {
            int[,] arr = new int[4, 5];

            Console.WriteLine("row:" + arr.GetLength(0));  // row 4
            Console.WriteLine("col:" + arr.GetLength(1));  //col 5
            Console.WriteLine("cells:" + arr.Length);

            foreach (int i in arr)   // accessing two dimensional array
                Console.WriteLine(i + "");
            Console.WriteLine("\n");

            int[,] matrix = { { 10, 20 },{ 30,40 }};

            Console.WriteLine(matrix[1, 0]);
            Console.WriteLine("\n");
            int x=0;
            //assign values to two dimensional array
            for(int i=0; i<arr.GetLength(0); i++)
            {
                for(int j=0; j<arr.GetLength(1); j++)
                {
                    x += 5;
                    arr[i,j] = x;

                //    Console.WriteLine(arr[i, j]+"");
                }
               
            }

            // access two dimensional array values
            for(int i=0;i< matrix.GetLength(0); i++)
            {
                for(int j=0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i,j]);
                    Console.WriteLine();
                }
            }
            
        }
    }
}
