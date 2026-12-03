using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrosswordSolver
{

    internal class CrosswordPlayer
    {
        private Crossword currentCrossword { get; set; }

        private readonly CrosswordIO crosswordIO = new CrosswordIO();
        private int cursorX;
        private int cursorY;

        // Initialises the guess grid and handles player actions until the player exits or wins
        public CrosswordPlayer(Crossword crossword)
        {

            currentCrossword = crossword;
            currentCrossword.UpdateGuessGrid();

            ConsoleKey pressedKey;

            do
            {
                Console.Clear();
                crosswordIO.DisplayCrossword(currentCrossword);
                crosswordIO.DisplayClues(currentCrossword);

                cursorX = 8;
                cursorY = 7 + (currentCrossword.crosswordHeight * 2);
                Console.CursorVisible = false;

                Console.ForegroundColor = ConsoleColor.Green;

                Console.SetCursorPosition(cursorX, cursorY);
                Console.Write("Press:");
                cursorY++;
                Console.SetCursorPosition(cursorX, cursorY);
                Console.Write("'S' to pick a clue");
                cursorY++;
                Console.SetCursorPosition(cursorX, cursorY);
                Console.Write("'Tab' to submit crossword");
                cursorY++;
                Console.SetCursorPosition(cursorX, cursorY);
                Console.Write("'Esc' to exit the player");

                Console.ResetColor();

                pressedKey = Console.ReadKey(true).Key;

                switch (pressedKey)
                {
                    case ConsoleKey.S:
                        MakeAGuess();
                        break;
                    case ConsoleKey.Tab:
                        if (SubmitCrossword())
                            pressedKey = ConsoleKey.Escape;
                        break;

                }
            } while (pressedKey != ConsoleKey.Escape);

        }

        // Prompts for an answer to a selected clue and records the guess
        private void MakeAGuess()
        {
            Console.Clear();

            // Stop if there are no clues to solve
            if (currentCrossword.wordList.Count == 0)
            {
                crosswordIO.DisplayCrossword(currentCrossword);

                cursorX = (currentCrossword.crosswordWidth * 6) + 10;
                cursorY = 6;
                Console.SetCursorPosition(cursorX, cursorY);

                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("No clues exist!");
                Thread.Sleep(2000);

                return;
            }

            string guessInput;
            int selectedClueIndex;
            WordClue selectedClue;

            cursorX = 8;
            cursorY = 7 + (currentCrossword.crosswordHeight * 2);

            Console.SetCursorPosition(cursorX, cursorY);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Navigate clues using 'up'");
            cursorY++;
            Console.SetCursorPosition(cursorX, cursorY);
            Console.Write("or 'down' arrow keys.");
            cursorY++;
            Console.SetCursorPosition(cursorX, cursorY);
            Console.Write("Press 'Enter' to select");
            Console.ResetColor();

            // Let the user select a clue from the list
            selectedClueIndex = crosswordIO.NavigateClues(currentCrossword);

            selectedClue = currentCrossword.wordList[selectedClueIndex];

            Console.Clear();
            crosswordIO.DisplayCrossword(currentCrossword, selectedClue: selectedClueIndex);

            cursorX = (currentCrossword.crosswordWidth * 6) + 10;
            cursorY = 6;

            Console.SetCursorPosition(cursorX, cursorY);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Clue: " + selectedClue.clue);
            Console.ResetColor();

            cursorY += 2;

            // Ensure the user enters an answer of the correct length
            bool validAnswer = false;
            Console.SetCursorPosition(cursorX, cursorY);
            Console.Write("Answer: ");
            cursorY++;
            Console.CursorVisible = true;
            do
            {
                guessInput = UtilityFunctions.GetRequiredInput("", cursorX, cursorY);

                if (guessInput.Length != selectedClue.answer.Length)
                {
                    UtilityFunctions.WriteErrorMessage($"Answer must be {selectedClue.answer.Length} letters!", cursorX, cursorY);
                }
                else
                {
                    validAnswer = true;
                }
            } while (!validAnswer);

            currentCrossword.AddGuess(guessInput, selectedClue.clue, selectedClue.direction, selectedClue.startX, selectedClue.startY);

        }

        // Compares the entered grid with the crossword's answer grid
        private bool SubmitCrossword()
        {
            int rowCount;

            // Build 2D list of user's answers
            List<List<char>> guessGrid = new List<List<char>>();
            rowCount = 0;
            foreach (List<CrosswordCell> row in currentCrossword.crosswordGrid)
            {
                guessGrid.Add(new List<char>());
                foreach (CrosswordCell cell in row)
                {
                    guessGrid[rowCount].Add(cell.letter);
                }
                rowCount++;
            }

            // Switch the crossword to contain the answers
            currentCrossword.UpdateGrid();

            // Build a 2D list of the answers
            List<List<char>> answerGrid = new List<List<char>>();
            rowCount = 0;
            foreach (List<CrosswordCell> row in currentCrossword.crosswordGrid)
            {
                answerGrid.Add(new List<char>());
                foreach (CrosswordCell cell in row)
                {
                    answerGrid[rowCount].Add(cell.letter);
                }
                rowCount++;
            }

            // Compare every character in both grids to verify user has answered correctly
            bool gridsMatch = true;
            foreach (var (indexY, crosswordRow) in guessGrid.Select((row, y) => (y, row)))
            {
                foreach (var (indexX, cell) in crosswordRow.Select((cell, x) => (x, cell)))
                {
                    if (cell != answerGrid[indexY][indexX])
                    {
                        gridsMatch = false;
                    }
                }
            }

            if (gridsMatch)
            {
                Console.Clear();

                Console.SetCursorPosition(5, 2);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("Crossword answered correctly. Well done!");
                Thread.Sleep(2000);

                return true;
            }
            else
            {
                Console.Clear();

                Console.SetCursorPosition(5, 2);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("There are one or more cells placed incorrectly. Try again!");
                Thread.Sleep(2500);

                currentCrossword.UpdateGuessGrid();

                return false;
            }
        }

    }
}
