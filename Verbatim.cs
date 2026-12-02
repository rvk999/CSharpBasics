using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class Verbatim
    {
        static void Main(string[] args)
        {
            //A verbatim string literal in C# is a string prefixed with the @ symbol. It allows us to write strings without treating backslashes (\) as escape sequences.

            string oldPath = "C:\\Users\\Ravi\\Documents\\file.txt"; // This is a regular string literal, and we need to escape the backslashes.

            Console.WriteLine("oldpath:" + oldPath);
            string path = @"C:\Users\Ravi\Documents\file.txt"; // This is a verbatim string literal, and we don't need to escape the backslashes.
            Console.WriteLine("Newpath:" + path);
            string multiLineString = @"This is a multi-line 
            string";            // Verbatim string literals can also span multiple lines, preserving the line breaks and whitespace.
            Console.WriteLine(multiLineString);
        }
    }
}
