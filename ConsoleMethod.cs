using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class ConsoleMethod
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello");
            Console.WriteLine("Ravi");
            Console.WriteLine("How are you?");

            //print message side by side
            Console.Write("Hello");
            Console.Write("Ravi");
            Console.Write("How are you?");

            Console.ReadKey(); // wait for user input before closing the console window

            Console.Clear();

            Console.WriteLine("Enter your name: ");
            string name = Console.ReadLine(); // read user input from the console
            Console.WriteLine("Hello, " + name + "!");
            Console.ReadLine();

        }
    }
}
