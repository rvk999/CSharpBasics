using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class DynamicType
    {
        static void Main(string[] args)
        {


            //The dynamic variable can reference values of different runtime types.
            dynamic value1 = 100;

            value1 = "Hello";
            value1 = true;
            value1 = 45.5;

            Console.WriteLine(value1);

            dynamic employee = new ExpandoObject();

            // Add properties at runtime
            employee.Id = 101;
            employee.Name = "Ravi";
            employee.Department = "IT";

            Console.WriteLine(employee.Id);
            Console.WriteLine(employee.Name);
            Console.WriteLine(employee.Department);


            //The code compiles because number is dynamic.

           // But when executed, it throws a RuntimeBinderException because an integer does not have a ToUpper() method.
                        dynamic value = 100;

            try
            {
                Console.WriteLine(value.ToUpper());
            }
            catch (RuntimeBinderException ex)
            {
                Console.WriteLine("Invalid dynamic operation");
                Console.WriteLine(ex.Message);
            }
        }
    }
}
