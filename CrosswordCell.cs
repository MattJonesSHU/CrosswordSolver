using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrosswordSolver
{
    // Represents one grid square and the words that pass through it
    internal class CrosswordCell
    {
        public char letter;
        public List<ParentWord> parentWords;

        // Creates a cell with its displayed letter and associated word references
        public CrosswordCell(char letter, List<ParentWord> parentWords)
        {
            this.letter = letter;
            this.parentWords = parentWords;
        }
    }

    // Identifies a word using a cell so crossings and direction conflicts can be checked
    internal class ParentWord
    {
        public string answer;
        public string direction;

        public ParentWord(string answer, string direction)
        {
            this.answer = answer;
            this.direction = direction;
        }
    }
}
