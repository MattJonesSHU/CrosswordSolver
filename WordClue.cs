using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrosswordSolver
{
    // Stores an answer, its clue, and its location and orientation in a crossword
    internal class WordClue
    {

        public string answer { get; set; }
        public string clue { get; set; }
        public string direction { get; set; }
        public int wordLength { get; set; }
        public int startX { get; set; }
        public int startY { get; set; }

        // Sets the placement details and determines the answer length
        public WordClue(string answer, string clue, string direction, int startX, int startY)
        {
            this.answer = answer;
            this.clue = clue;
            this.direction = direction;
            this.wordLength = answer.Length;
            this.startX = startX;
            this.startY = startY;
        }

    }
}
