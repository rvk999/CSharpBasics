using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class NullConditionalOperator
    {
        public string name { get; set; }
        public int? age { get; set; }
    

    
        static void Main(string[] args)
        {
            NullConditionalOperator obj2 = null;

            // The null-conditional operators safely return null instead of crashing
            string name = obj2?.name;
            int? age = obj2?.age;

            Console.WriteLine(name);
            Console.WriteLine(age);
        }
    }


}
