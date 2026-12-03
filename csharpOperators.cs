using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class csharpOperators
    {
        
        static void Main()
        {
            string name = "Ravi";
            int age = 34;

            Console.WriteLine(name.GetType());  // System.String  // used to identify actual datatype of  variable at run time
          

            Console.WriteLine(age.GetType());  //  System.Int32

            Console.WriteLine(typeof(string));  //System.String 
            Console.ReadKey();
        }
    }
}
