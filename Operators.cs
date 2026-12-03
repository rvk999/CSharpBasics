using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class Operators
    {
        static void Main(string[] args)
        {
            int a = 10;
            int b = 20;
            // Arithmetic Operators
            Console.WriteLine("Addition: " + (a + b));
            Console.WriteLine("Subtraction: " + (a - b));
            Console.WriteLine("Multiplication: " + (a * b));
            Console.WriteLine("Division: " + (a / b));
            Console.WriteLine("Modulus: " + (a % b));
            // Comparison Operators
            Console.WriteLine("Equal to: " + (a == b));
            Console.WriteLine("Not equal to: " + (a != b));
            Console.WriteLine("Greater than: " + (a > b));
            Console.WriteLine("Less than: " + (a < b));
            Console.WriteLine("Greater than or equal to: " + (a >= b));
            Console.WriteLine("Less than or equal to: " + (a <= b));
            // Logical Operators
            bool x = true;
            bool y = false;
            Console.WriteLine("Logical AND: " + (x && y)); 
            Console.WriteLine("Logical OR: " + (x || y));
            Console.WriteLine("Logical NOT: " + (!x));
            // Assignment Operators
            int c = 5;
            c += 10; // c = c + 10
            Console.WriteLine("Assignment Operator += : " + c);

            c -= 3; // c = c - 3
            Console.WriteLine("Assignment Operator -= : " + c);

            c *= 2; // c = c * 2
            Console.WriteLine("Assignment Operator *= : " + c);

            c /= 4; // c = c / 4
            Console.WriteLine("Assignment Operator /= : " + c);

            c %= 3; // c = c % 3
            Console.WriteLine("Assignment Operator %= : " + c);

            int a1 = 5;
            int b1 = a1++;
            Console.WriteLine($"{a1}, {b1}"); // 6,5
        }
    }

}

