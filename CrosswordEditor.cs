using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CrosswordSolver
{

    internal class CrosswordEditor
    {

        private Crossword currentCrossword { get; set; }

        private readonly CrosswordIO crosswordIO = new CrosswordIO();
        private int cursorX;
        private int cursorY;

        // Initializes the grid and runs the editor until the user presses Escape
        public CrosswordEditor(Crossword crossword)
        {
            currentCrossword = crossword;
            currentCrossword.UpdateGrid();

            ConsoleKey pressedKey;

            do
            {
                Console.Clear();
                crosswordIO.DisplayCrossword(currentCrossword);
                crosswordIO.DisplayClues(currentCrossword);

                cursorX = 8;
                cursorY = 7 + (currentCrossword.crosswordHeight * 2);
                Console.CursorVisible = false;

                Console.SetCursorPosition(cursorX, cursorY);
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write($"Published Status: {currentCrossword.published}");

                Console.ForegroundColor = ConsoleColor.Green;

                cursorY += 2;
                Console.SetCursorPosition(cursorX, cursorY);
                Console.Write("Press:");
                cursorY++;
                Console.SetCursorPosition(cursorX, cursorY);
                Console.Write("'A' to add a new word");
                cursorY++;
                Console.SetCursorPosition(cursorX, cursorY);
                Console.Write("'E' to edit a clue");
                cursorY++;
                Console.SetCursorPosition(cursorX, cursorY);
                Console.Write("'D' to delete a word");
                cursorY++;
                Console.SetCursorPosition(cursorX, cursorY);
                Console.Write("'S' to save crossword draft");
                cursorY++;
                Console.SetCursorPosition(cursorX, cursorY);
                Console.Write("'P' to publish crossword");
                cursorY++;
                Console.SetCursorPosition(cursorX, cursorY);
                Console.Write("'Esc' to exit the editor");

                Console.ResetColor();

                pressedKey = Console.ReadKey(true).Key;

                switch (pressedKey)
                {
                    case ConsoleKey.A:
                        AddWord();
                        break;
                    case ConsoleKey.E:
                        EditWord();
                        break;
                    case ConsoleKey.D:
                        DeleteWord();
                        break;
                    case ConsoleKey.S:
                        SaveCrossword();
                        break;
                    case ConsoleKey.P:
                        PublishCrossword();
                        break;

                }
            } while (pressedKey != ConsoleKey.Escape);
            

        }

        // Selects a starting cell, validates the placement, and adds the word and clue
        private void AddWord()
        {
            string inputWord;
            string inputDirection;
            string inputClue;

            Console.Clear();
            crosswordIO.DisplayCrossword(currentCrossword);

            cursorX = (currentCrossword.crosswordWidth * 6) + 10;
            cursorY = 6;

            Console.SetCursorPosition(cursorX, cursorY);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Add Word");
            Console.ResetColor();

            cursorY += 2;
            Console.SetCursorPosition(cursorX, cursorY);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Navigate the crossword using the arrow keys,");
            cursorY++;
            Console.SetCursorPosition(cursorX, cursorY);
            Console.Write("then press 'enter' to select a spot.");
            Console.ResetColor();

            // Let the user select the word's starting position in the grid
            int xCoord;
            int yCoord;
            (xCoord, yCoord) = crosswordIO.NavigateCrossword(currentCrossword);

            cursorY +=2;
            Console.CursorVisible = true;

            inputWord = UtilityFunctions.GetRequiredInput("Enter word: ", cursorX, cursorY);

            cursorY += 2;
            bool validDirection = false;
            // Ensure the user enters a valid direction
            do
            {
                inputDirection = UtilityFunctions.GetRequiredInput("Enter direction ('A' for across, 'D' for down): ", cursorX, cursorY).ToUpper();

                if (inputDirection != "A" && inputDirection != "D")
                {
                    UtilityFunctions.WriteErrorMessage("Invalid direction! Enter 'A' for across, or 'D' for down.", cursorX, cursorY);

                    validDirection = false;
                }
                else
                {
                    validDirection = true;
                }
            } while (!validDirection);

            int wordLength = inputWord.Length;
            bool validWord = true;
            string errorMessage = "";

            // Check that the answer fits within the grid in the selected direction
            if (inputDirection == "A")
            {
                inputDirection = "across";
                if (((currentCrossword.crosswordWidth - xCoord) < wordLength))
                {
                    errorMessage = "Word will not fit in grid!";
                    validWord = false;
                }

            }
            else if (inputDirection == "D")
            {
                inputDirection = "down";
                if (((currentCrossword.crosswordHeight - yCoord) < wordLength))
                {
                    errorMessage = "Word will not fit in grid!";
                    validWord = false;
                }
            }

            if (validWord)
            {
                int xCell = xCoord;
                int yCell = yCoord;
                // Allow matching crossings, but prevent overlaps in the same direction
                foreach (char letter in inputWord)
                {
                    // Read the letter and word placements already stored in this cell
                    CrosswordCell existingCell = currentCrossword.crosswordGrid[yCell][xCell];

                    // Check whether a word already runs through this cell in the same direction
                    bool directionConflict = false;
                    foreach (ParentWord existingWord in existingCell.parentWords)
                    {
                        if (existingWord.direction == inputDirection)
                        {
                            directionConflict = true;
                            break;
                        }
                    }

                    // Reject mismatched crossings and placements that overlap in the same direction
                    if ((existingCell.letter != letter && existingCell.letter != '*') || directionConflict)
                    {
                        errorMessage = "Remove conflicting word(s) before adding new word.";
                        validWord = false;
                        break;
                    }

                    if (inputDirection == "across")
                    {
                        xCell++;
                    }
                    else if (inputDirection == "down")
                    {
                        yCell++;
                    }
                }
            
            }

            if (!validWord)
            {
                UtilityFunctions.WriteErrorMessage(errorMessage, cursorX, cursorY);
            }
            else
            {
                cursorY += 2;
                Console.SetCursorPosition(cursorX, cursorY);
                Console.Write("Enter a clue:");
                cursorY++;
                inputClue = UtilityFunctions.GetRequiredInput("", cursorX, cursorY);

                currentCrossword.AddWordClue(inputWord, inputClue, inputDirection, xCoord, yCoord);
            }


        }

        // Selects an existing clue and replaces its text
        private void EditWord()
        {
            Console.Clear();

            // Stop if there are no clues to edit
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

            string newClueInput;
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
            Console.Write("Current Clue: " + selectedClue.clue);
            Console.ResetColor();

            cursorY+=2;
            Console.SetCursorPosition(cursorX, cursorY);
            Console.Write("New Clue: ");
            cursorY++;
            Console.CursorVisible = true;
            newClueInput = UtilityFunctions.GetRequiredInput("", cursorX, cursorY);

            currentCrossword.wordList[selectedClueIndex].clue = newClueInput;

        }

        // Selects a clue and removes its word from the crossword
        private void DeleteWord()
        {
            Console.Clear();

            // Stop if the clue list is empty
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

            int selectedClue;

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
            Console.Write("Press 'Enter' to select.");
            Console.ResetColor();

            selectedClue = crosswordIO.NavigateClues(currentCrossword);
            currentCrossword.DeleteWordClue(selectedClue);
        }

        // Writes the current crossword to the repository
        private void SaveCrossword()
        {
            CrosswordRepository.SaveCrossword(currentCrossword);
        }

        // Confirms and saves a change to the crossword's published status
        private void PublishCrossword()
        {
            if (currentCrossword.wordList.Count == 0)
            {
                UtilityFunctions.WriteErrorMessage("Cannot publish an empty crossword!", (currentCrossword.crosswordWidth * 6) + 10, 5);
                return;
            }

            string confirmPublish;

            if (currentCrossword.published)
            {
                confirmPublish = Menu.displayMenu(new List<List<string>> { new List<string> { "Yes" }, new List<string> { "No" } }, "Are you sure you want to un-publish this crossword?");

                if (confirmPublish == "Yes")
                {
                    currentCrossword.published = false;
                    SaveCrossword();
                }
            }
            else
            {
                confirmPublish = Menu.displayMenu(new List<List<string>> { new List<string> { "Yes" }, new List<string> { "No" } }, "Are you sure you're ready to publish this crossword?");

                if (confirmPublish == "Yes")
                {
                    currentCrossword.published = true;
                    SaveCrossword();
                }
            }

        }


    }
}
