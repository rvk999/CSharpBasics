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

            Console.WriteLine(fileName.StartsWith("Shipment")); //TRUE
            Console.WriteLine(fileName.EndsWith(".xml")); //TRUE

            // Split(char separator): Breaks a string into an array of substrings based on a delimiter character.

            //string.Join(string separator, IEnumerable values): The exact opposite of Split; combines an array or list of strings into a single string, separated by a delimiter.

   

            string csv = "apple,banana,orange";
            string[] fruits = csv.Split(',');             // ["apple", "banana", "orange"]

            foreach(var fruit in fruits)
            {
                Console.WriteLine(fruit);
            }
            string joined = string.Join(" | ", fruits);   // "apple | banana | orange"

            Console.WriteLine(joined);

            //IndexOf(string value): Returns the zero-based index of the first occurrence of a substring. Returns -1 if not found.

            // LastIndexOf(string value): Returns the index of the last occurrence.


            string path = "C:/Documents/report.pdf";

            bool isPdf = path.EndsWith(".pdf");           // True
            bool hasDocs = path.Contains("Documents");    // True
            int slashIndex = path.IndexOf("/");           // 2
            int lastindex = path.LastIndexOf("/");     // 12

            Console.WriteLine(isPdf);
            Console.WriteLine(hasDocs);
            Console.WriteLine(slashIndex);
            Console.WriteLine(lastindex);
            Console.ReadKey();

            //Equals() compares strings for equality.
            string a = "Ravi";
            string b = "ravi";

            Console.WriteLine(a.Equals(b));  //false

            Console.WriteLine(
                a.Equals(b, StringComparison.OrdinalIgnoreCase)); //true

            //   string.IsNullOrEmpty(string value): Returns true if the string is null or ""(empty).

            //   string.IsNullOrWhiteSpace(string value): Returns true if the string is null, empty, or consists only of whitespace characters(spaces, tabs, newlines).

            string input1 = null;
            string input2 = "   ";
            string input3 = "Data";

            bool check1 = string.IsNullOrEmpty(input1);         // True
            bool check2 = string.IsNullOrWhiteSpace(input2);    // True
            bool check3 = string.IsNullOrWhiteSpace(input3);    // False

            string? a1 = null;
            string b1 = "";
            string c1 = "   ";

            Console.WriteLine(string.IsNullOrEmpty(a1));  //true
            Console.WriteLine(string.IsNullOrEmpty(b1));  //true
            Console.WriteLine(string.IsNullOrEmpty(c1));  //false

            Console.WriteLine(string.IsNullOrWhiteSpace(c1)); //true

            //Strings are immutable in C#. This means their content cannot be changed after creation.
            //Strings are immutable, which means we are creating new memory every time instead of working on existing memory.
            string str = string.Empty;

            for (int i = 0; i < 1000; i++)
            {
                str += "Modified ";
            }

            string name5 = "Ravi";

            name = name5.Replace("Ravi", "Kiran");

            Console.WriteLine(name5);
            //StringBuilder is a mutable type, that means we are using the same memory location and keep on appending/modifying the stuff to one instance
            StringBuilder strB = new StringBuilder();

            for (int i = 0; i < 10000; i++)
            {
                strB.Append("Modified ");
            }

   


            StringBuilder sb = new StringBuilder();

            sb.Append("Hello");
            sb.Append(" ");
            sb.Append("Ravi");

            Console.WriteLine(sb.ToString());
        }
    }
}
