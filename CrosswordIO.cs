using System;

namespace CrosswordSolver
{
    // Handles console rendering and keyboard navigation for a crossword
    internal class CrosswordIO
    {
        // Draws the crossword and optionally highlights a cell or selected clue
        public void DisplayCrossword(Crossword crossword, int selectedX = -1, int selectedY = -1, int selectedClue = -1)
        {
            int displayXCoord = 8;
            int displayYCoord = 3;

            Console.SetCursorPosition(displayXCoord, displayYCoord);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(crossword.crosswordName);
            Console.ResetColor();

            displayYCoord++;
            for (int y = 0; y < crossword.crosswordGrid.Count; y++)
            {
                displayYCoord += 2;
                Console.SetCursorPosition(displayXCoord, displayYCoord);

                for (int x = 0; x < crossword.crosswordGrid[y].Count; x++)
                {
                    CrosswordCell cell = crossword.crosswordGrid[y][x];

                    // Checks if the current cell is part of a clue's answer
                    bool isSelectedClueCell = false;
                    if (selectedClue != -1)
                    {
                        WordClue word = crossword.wordList[selectedClue];
                        if (word.direction == "across")
                        {
                            if (y == word.startY && x >= word.startX && x < word.startX + word.answer.Length)
                                isSelectedClueCell = true;
                            else
                                isSelectedClueCell = false;
                            
                        }
                        else if (word.direction == "down")
                        {
                            if (x == word.startX && y >= word.startY && y < word.startY + word.answer.Length)
                                isSelectedClueCell = true;
                            else
                                isSelectedClueCell = false;
                        }
                    }

                    // Highlights the cell if it being selected, or if it part of a selected clue's answer
                    if ((selectedX == x && selectedY == y) || isSelectedClueCell)
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                    }

                    Console.Write($"{Char.ToUpper(cell.letter)}    ");
                    Console.ResetColor();
                }
            }
        }

        // Displays the crossword clues and optionally highlights the selected one
        public void DisplayClues(Crossword crossword, int selectedClue = -1)
        {
            int displayXCoord = (crossword.crosswordWidth * 6) + 10;
            int displayYCoord = 6;

            for (int wordIndex = 0; wordIndex < crossword.wordList.Count; wordIndex++)
            {
                Console.SetCursorPosition(displayXCoord, displayYCoord);

                if (selectedClue == wordIndex)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.BackgroundColor = ConsoleColor.Blue;
                }

                Console.Write($"{wordIndex + 1}: {crossword.wordList[wordIndex].clue}");
                Console.ResetColor();
                displayYCoord += 2;
            }
        }

        // Lets the user select a grid cell with the arrow keys and Enter
        public (int x, int y) NavigateCrossword(Crossword crossword)
        {
            int selectedX = 0;
            int selectedY = 0;
            Console.CursorVisible = false;

            ConsoleKey pressedKey;
            do
            {
                DisplayCrossword(crossword, selectedX, selectedY);

                pressedKey = Console.ReadKey(true).Key;
                switch (pressedKey)
                {
                    case ConsoleKey.UpArrow:
                        if (selectedY != 0)
                        {
                            selectedY--;
                        }
                        break;
                    case ConsoleKey.DownArrow:
                        if (selectedY != crossword.crosswordHeight - 1)
                        {
                            selectedY++;
                        }
                        break;
                    case ConsoleKey.LeftArrow:
                        if (selectedX != 0)
                        {
                            selectedX--;
                        }
                        break;
                    case ConsoleKey.RightArrow:
                        if (selectedX != crossword.crosswordWidth - 1)
                        {
                            selectedX++;
                        }
                        break;
                }
            } while (pressedKey != ConsoleKey.Enter);

            return (selectedX, selectedY);
        }

        // Lets the user select a clue with the arrow keys and Enter; returns -1 if none exist
        public int NavigateClues(Crossword crossword)
        {
            if (crossword.wordList.Count == 0)
            {
                return -1;
            }

            int selectedClue = 0;
            Console.CursorVisible = false;

            ConsoleKey pressedKey;
            do
            {
                DisplayCrossword(crossword, selectedClue: selectedClue);
                DisplayClues(crossword, selectedClue);

                pressedKey = Console.ReadKey(true).Key;
                switch (pressedKey)
                {
                    case ConsoleKey.UpArrow:
                        if (selectedClue != 0)
                        {
                            selectedClue--;
                        }
                        break;
                    case ConsoleKey.DownArrow:
                        if (selectedClue < crossword.wordList.Count - 1)
                        {
                            selectedClue++;
                        }
                        break;
                }
            } while (pressedKey != ConsoleKey.Enter);

            return selectedClue;
        }
    }
}
