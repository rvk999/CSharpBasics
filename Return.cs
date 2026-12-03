using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class Return
    {

        static int Add(int x, int y)   
        {
            int result = x + y;
            return result; //Return a value from a method
        }

        static void checkAge(int age)  
        {
            if (age > 18)
            {
                Console.WriteLine("Adult");
                return; //Using return in a void method
            }
            Console.WriteLine("Teenage");

        }
        static void Main(string[] args)
        {
            int total = Add(10, 30);
            Console.WriteLine(total);
            checkAge(13);
        }
    }
}
