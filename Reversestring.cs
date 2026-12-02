using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasics
{
    internal class Reversestring
    {
        static void Main()
        {
            // Ask the user to enter a string.
            Console.Write("Enter a string: ");

            // Read the full line, including spaces.
            // If no input is available, use an empty string.
            string text = Console.ReadLine() ?? "";

            // Print the label and keep the cursor on the same line.
            Console.Write("Reversed string: ");

            // String indexes start at 0, so the last index is text.Length - 1.
            // Start at the last index and move back one position with i--.
            // The condition i >= 0 ensures we also print the first character.
            for (int i = text.Length - 1; i >= 0; i--)
            {
                // Print the character at index i without starting a new line.
                Console.Write(text[i]);
            }

            // Move to the next line after printing all the characters.
            Console.WriteLine();
        }
    }
}
