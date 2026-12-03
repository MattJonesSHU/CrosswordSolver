using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CrosswordSolver
{

    internal class Crossword
    {

        public string crosswordName { get; set; }
        public int crosswordWidth { get; set; }
        public int crosswordHeight { get; set; } 
        public List<WordClue> wordList { get; set; }
        public List<WordClue> guessList { get; set; }
        public bool published { get; set; }

        public List<List<CrosswordCell>> crosswordGrid = new List<List<CrosswordCell>>();

        // Creates a crossword and initialises an empty grid with the requested dimensions
        public Crossword(string crosswordName, int crosswordWidth, int crosswordHeight, List<WordClue> wordList, bool published)
        {
            this.crosswordName = crosswordName;
            this.crosswordWidth = crosswordWidth;
            this.crosswordHeight = crosswordHeight;
            this.wordList = wordList;
            this.guessList = new List<WordClue>();
            this.published = published;

            for (int y = 0; y < crosswordHeight; y++)
            {
                crosswordGrid.Add(new List<CrosswordCell>());
                for (int x = 0; x < crosswordWidth; x++)
                {
                    crosswordGrid[y].Add(new CrosswordCell('*', new List<ParentWord>()));
                }
            }
        }

        // Rebuilds every grid cell from the current word list
        public void UpdateGrid()
        {
            // Clear the previous layout before drawing the current answers again
            foreach (List<CrosswordCell> row in crosswordGrid)
            {
                foreach (CrosswordCell cell in row)
                {
                    cell.letter = '*';
                    cell.parentWords.Clear();
                }
            }

            foreach (WordClue word in wordList)
            {
                int xCell = word.startX;
                int yCell = word.startY;

                // Each answer letter occupies one cell, moving in the word's direction
                foreach (char letter in word.answer)
                {
                    crosswordGrid[yCell][xCell].letter = letter;
                    // Store the word details alongside each letter for crossing checks
                    crosswordGrid[yCell][xCell].parentWords.Add(new ParentWord(word.answer, word.direction));
                    if (word.direction == "down")
                    {
                        yCell++;
                    }
                    else if (word.direction == "across")
                    {
                        xCell++;
                    }
                }
            }
        }

        // Rebuilds the grid from the player's current guesses
        public void UpdateGuessGrid()
        {
            foreach (List<CrosswordCell> row in crosswordGrid)
            {
                foreach (CrosswordCell cell in row)
                {
                    cell.letter = '*';
                    cell.parentWords.Clear();
                }
            }

            foreach (WordClue word in guessList)
            {
                int xCell = word.startX;
                int yCell = word.startY;

                // Each answer letter occupies one cell, moving along its stored direction
                foreach (char letter in word.answer)
                {
                    crosswordGrid[yCell][xCell].letter = letter;
                    if (word.direction == "down")
                    {
                        yCell++;
                    }
                    else if (word.direction == "across")
                    {
                        xCell++;
                    }
                }
            }
        }

        // Adds a clue and refreshes the grid to show its letters and crossings
        public void AddWordClue(string answer, string clue, string direction, int startX, int startY)
        {
            wordList.Add(new WordClue(answer.ToLower(), clue, direction, startX, startY));
            UpdateGrid();
        }

        // Removes the selected clue and rebuilds the grid without its answer
        public void DeleteWordClue(int index)
        {
            wordList.RemoveAt(index);
            UpdateGrid();
        }

        // Records a player's answer and refreshes the grid to show the current guesses
        public void AddGuess(string answer, string clue, string direction, int startX, int startY)
        {
            guessList.Add(new WordClue(answer.ToLower(), clue, direction, startX, startY));
            UpdateGuessGrid();
        }

    }
}
