using Microsoft.VisualBasic;
using System;
using System.Buffers.Text;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class stringMethods
    {
        static void Main()
        {
            //Trim(), TrimStart(), and TrimEnd() methods remove whitespace from the beginning or end of a string
           
            string name = "   Ravi   ";

            Console.WriteLine($"[{name.Trim()}]");      //[Ravi]
            Console.WriteLine($"[{name.TrimStart()}]"); //[Ravi  ]
            Console.WriteLine($"[{name.TrimEnd()}]");   //[   RAvi]
            Console.ReadKey();
         
            //Length() returns the length of a string.
            string name1 = "Ravi";
            Console.WriteLine(name1.Length);//4
         
            //ToUpper() and ToLower() methods convert strings to uppercase and lowercase.
             Console.WriteLine(name1.ToUpper());// RAVI
            Console.WriteLine(name1.ToLower()); //ravi

          //Substring() extracts part of an existing string and returns a new string.
            string name2 = "RaviKiran";

            Console.WriteLine(name2.Substring(0, 4));  //Ravi
            Console.WriteLine(name2.Substring(4, 5));   //Kiran

//            Substring(int startIndex, int length): Extracts a portion of the string.If you omit the length, it extracts everything to the end of the string.

//Replace(string oldValue, string newValue): Replaces all occurrences of a specified substring with a new one.

//Remove(int startIndex, int count): Deletes a specified number of characters.

//Insert(int startIndex, string value): Inserts a substring at a specific index.
            string text = "Hello World";

            string sub = text.Substring(0, 5);            // "Hello"
            string replaced = text.Replace("World", "C#");// "Hello C#"
            string removed = text.Remove(5);              // "Hello" (removes from index 5 to end)
            string inserted = text.Insert(5, " Beautiful");// "Hello Beautiful World"
            Console.WriteLine(replaced);
            Console.WriteLine(inserted);
            Console.WriteLine(removed);
            Console.WriteLine(sub);

            //Contains() checks whether a string contains particular text.

            string message = "Learning CSharp";

            Console.WriteLine(message.Contains("CSharp")); //true
            Console.WriteLine(message.Contains("Java"));// false

            //case-insensitive ordinal check:
            string name4 = "RAVI";

            bool result = name4.Contains(
                "ravi",
                StringComparison.OrdinalIgnoreCase);

            Console.WriteLine(result); // True

            // . StartsWith() and EndsWith() methods check whether text starts or ends with a specified value.

            string fileName = "Shipment.xml";

            Console.WriteLine(fileName.StartsWith("Shipment"));
            Console.WriteLine(fileName.EndsWith(".xml"));

           // Split(char separator): Breaks a string into an array of substrings based on a delimiter character.

            //string.Join(string separator, IEnumerable values): The exact opposite of Split; combines an array or list of strings into a single string, separated by a delimiter.



            string csv = "apple,banana,orange";
            string[] fruits = csv.Split(',');             // ["apple", "banana", "orange"]

            string joined = string.Join(" | ", fruits);   // "apple | banana | orange"
        }
    }
}
