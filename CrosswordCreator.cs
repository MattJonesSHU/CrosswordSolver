using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrosswordSolver
{

    internal class CrosswordCreator
    {
        // Prompts for a title and dimensions, enforcing the supported grid size
        static public void CreateCrossword()
        {
            string crosswordTitle;
            int crosswordWidth;
            int crosswordHeight;

            int cursorX = 5;
            int cursorY = 3;

            Console.Clear();

            Console.CursorVisible = true;
            Console.SetCursorPosition(cursorX, cursorY);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Create New Crossword");
            Console.ResetColor();

            cursorY += 3;
            bool validTitle;
            do
            {
                crosswordTitle = UtilityFunctions.GetRequiredInput("Enter Crossword Title: ", cursorX, cursorY);

                // Check crossword title is unique
                if (File.Exists($"../../../Data/Crosswords/{crosswordTitle}.json"))
                {
                    validTitle = false;
                    UtilityFunctions.WriteErrorMessage("Crossword already exists! Enter a unique title", cursorX, cursorY);
                }
                else
                {
                    validTitle = true;
                }
            } while (!validTitle);

            // Require both dimensions to be integers between 5 and 9, inclusive
            cursorY += 2;
            bool validWidth;
            do
            {
                string widthInput = UtilityFunctions.GetRequiredInput("Enter Crossword Width (Min 5, Max 9): ", cursorX, cursorY);
                validWidth = int.TryParse(widthInput, out crosswordWidth)
                    && crosswordWidth >= 5
                    && crosswordWidth <= 9;

                if (!validWidth)
                {
                    UtilityFunctions.WriteErrorMessage("Enter an integer from 5 to 9.", cursorX, cursorY);
                }
            } while (!validWidth);

            cursorY += 2;
            bool validHeight;
            do
            {
                string heightInput = UtilityFunctions.GetRequiredInput("Enter Crossword Height (Min 5, Max 9): ", cursorX, cursorY);
                validHeight = int.TryParse(heightInput, out crosswordHeight)
                    && crosswordHeight >= 5
                    && crosswordHeight <= 9;

                if (!validHeight)
                {
                    UtilityFunctions.WriteErrorMessage("Enter an integer from 5 to 9.", cursorX, cursorY);
                }
            } while (!validHeight);

            // Create a crossword using the title and dimensions entered above
            Crossword newCrossword = new Crossword(crosswordTitle, crosswordWidth, crosswordHeight, new List<WordClue>(), false);

            // Open the editor for the newly created crossword
            new CrosswordEditor(newCrossword);

        }
    }
}
