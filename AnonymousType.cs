using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class AnonymousType
    {
        static void Main(string[] args)
        {
            var employee = new //anonymous type
            {
                empname = "Ravi",
                employeeid = "e597",
                age=34,



                    Address = new  // an anonymous type inside another anonymous type
                   {
                    City = "Hyderabad",
                     Country = "India"
                    }
            };

            Console.WriteLine(employee.employeeid);
            Console.WriteLine(employee.empname);
            Console.WriteLine(employee.age);
            Console.WriteLine(employee.Address.City);
            Console.WriteLine(employee.Address.Country);

        }
    }
}
