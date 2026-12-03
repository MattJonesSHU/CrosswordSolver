using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrosswordSolver
{

    internal class Menu
    {
        // Treats each inner list as a row of options and returns the selected option
        static public string displayMenu(List<List<string>> options, string menuTitle)
        {

            ConsoleKey pressedKey;
            int hoveredHorizontal = 0;
            int hoveredVertical = 0;

            do
            {
                Console.Clear();

                Console.SetCursorPosition(5, 3);
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine(menuTitle);
                Console.ResetColor();

                int cursorY = 6;
                int cursorX = 5;
                Console.SetCursorPosition(cursorX, cursorY);

                // Iterate through the options list
                int optionVerticalCount = 0;
                foreach (List<string> row in options)
                {
                    // Show the rest of the options in a row (the dropdown) if the row is selected
                    int optionHorizontalCount = 0;
                    if (optionVerticalCount == hoveredVertical)
                    {
                        foreach (string option in row)
                        {
                            if ((optionVerticalCount == hoveredVertical) && (optionHorizontalCount == hoveredHorizontal))
                            {
                                Console.BackgroundColor = ConsoleColor.White;
                                Console.ForegroundColor = ConsoleColor.Black;
                            }
                            Console.Write("| " + option + " ");
                            Console.ResetColor();

                            cursorX += option.Length + 4;
                            Console.SetCursorPosition(cursorX, cursorY);

                            optionHorizontalCount += 1;
                        }
                    }
                    // If row isn't selected, just show the first option
                    else
                    {
                        Console.Write("| " + row[0]);
                    }

                    cursorX = 5;
                    cursorY += 2;
                    Console.SetCursorPosition(cursorX, cursorY);

                    optionVerticalCount += 1;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                cursorY += 2;
                Console.SetCursorPosition(cursorX, cursorY);
                Console.WriteLine("Navigate the menu using the arrow keys,");
                cursorY++;
                Console.SetCursorPosition(cursorX, cursorY);
                Console.WriteLine("then press 'Enter' to select an option.");

                Console.ResetColor();

                // Record which arrow the user presses and move in that direction, select option if enter is pressed
                pressedKey = Console.ReadKey(true).Key;

                switch (pressedKey)
                {
                    case ConsoleKey.UpArrow:
                        if (hoveredHorizontal == 0)
                        {
                            hoveredVertical -= 1;
                            if (hoveredVertical < 0)
                                hoveredVertical = options.Count - 1;
                        }
                        break;

                    case ConsoleKey.DownArrow:
                        if (hoveredHorizontal == 0)
                        {
                            hoveredVertical += 1;
                            if (hoveredVertical == options.Count)
                                hoveredVertical = 0;
                        }
                        break;

                    case ConsoleKey.LeftArrow:
                        hoveredHorizontal -= 1;
                        if (hoveredHorizontal < 0)
                            hoveredHorizontal = options[hoveredVertical].Count - 1;
                        break;

                    case ConsoleKey.RightArrow:
                        hoveredHorizontal += 1;
                        if (hoveredHorizontal == options[hoveredVertical].Count)
                            hoveredHorizontal = 0;
                        break;
                }

            } while (pressedKey != ConsoleKey.Enter);

            return options[hoveredVertical][hoveredHorizontal];
        }
    }
}
