using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class BoxingUnboxing
    {
        static void Main(string[] args)
        {
            int a = 10; // value type
            object obj = a; // boxing: converting value type to reference type
            Console.WriteLine("Boxing: " + obj);
            int b = (int)obj; // unboxing: converting reference type back to value type
            Console.WriteLine("Unboxing: " + b);
            Console.ReadKey();
        }
    }
}
