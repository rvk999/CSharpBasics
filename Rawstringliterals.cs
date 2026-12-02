using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class Rawstringliterals
    {
        static void Main(string[] args)
        {
            // A raw string literal in C# is a string that is enclosed in triple quotes ("""). It allows us to write strings without treating backslashes (\) as escape sequences and also allows for multi-line strings.
            string oldPath = "C:\\Users\\Ravi\\Documents\\file.txt"; // This is a regular string literal, and we need to escape the backslashes.
            Console.WriteLine("oldpath:" + oldPath);
            string path = """C:\Users\Ravi\Documents\file.txt"""; // This is a raw string literal, and we don't need to escape the backslashes.
            Console.WriteLine("Newpath:" + path);
            string multiLineString = """
                This is a multi-line 
                 string
                """;            // Raw string literals can also span multiple lines, preserving the line breaks and whitespace.
            Console.WriteLine(multiLineString);


            string json = """
            {
                "user": "Alice",
                "role": "Admin"
            }
            """;

            Console.WriteLine(json);

            string name = "Bob";
            int age = 30;

            // Using $$ allows single { } to remain as literal JSON formatting
            string payload = $$"""
    {
        "name": "{{name}}",
        "age": {{age}},
        "isActive": true
    }
    """;
            Console.WriteLine(payload);

            // Opening with 4 quotes allows us to use 3 quotes safely inside the text.
            string codeTemplate = """"
            public string GetGreeting()
            {
                // The 3 quotes here are treated as normal text characters
                return """Hello, World!""";
            }
            """";

            Console.WriteLine(codeTemplate);
        }
    }
}
