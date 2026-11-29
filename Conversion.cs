using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class Conversion
    {

        static void Main()
        {
            int a = 10;
            string age = "100";

            string name = "ravi";
            decimal b = 100.5m;
            float f= 1f;
            double d = 233.5;

            

            Console.WriteLine(int.Parse(age));
            Console.WriteLine(Convert.ToInt32(age));
           // Console.WriteLine(Convert.ToInt32(name));// format exceptiom
            Console.WriteLine(Convert.ToInt32(b));
            Console.WriteLine(Convert.ToInt32(f));
            Console.WriteLine(Convert.ToInt32(d));
      
            int age1 = 25;

            // Concatenation
            Console.WriteLine("Name: " + name + ", Age: " + age1);

            // String.Format
            Console.WriteLine(
                string.Format("Name: {0}, Age: {1}", name, age1));

            // String Interpolation
            Console.WriteLine($"Name: {name}, Age: {age1}");

            string trackingNumber = "123456789";
            string carrier = "FedEx";
            string status = "Delivered";

            string message =
                $"Shipment {trackingNumber} via {carrier} is {status}.";

            Console.WriteLine(message);
        }
    }
}
