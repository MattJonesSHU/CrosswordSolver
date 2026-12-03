using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrosswordSolver
{

    internal class UtilityFunctions
    {

        // Shows an error briefly, then clears it from the same console position
        static public void WriteErrorMessage(string errorMessage, int cursorX, int cursorY)
        {
            cursorY++;

            Console.SetCursorPosition(cursorX, cursorY);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(errorMessage);

            Thread.Sleep(2000);

            Console.SetCursorPosition(cursorX, cursorY);
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Write(errorMessage);

            Console.ResetColor();
        }

        // Prompts repeatedly until the user enters non-whitespace text
        static public string GetRequiredInput(string prompt, int cursorX, int cursorY)
        {
            while (true)
            {
                Console.SetCursorPosition(cursorX, cursorY);
                Console.Write(new string(' ', Math.Max(0, Console.WindowWidth - cursorX)));
                Console.SetCursorPosition(cursorX, cursorY);

                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input;
                }
                
                WriteErrorMessage("Input cannot be empty.", cursorX, cursorY);
            }
        }

    }
}
