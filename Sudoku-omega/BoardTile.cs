using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Sudoku_omega
{
    internal class BoardTile 
    {
        // object represents a tile in a soduko board
        // it contains its current value and a list of the possible values 
        // it can logically have according to the given board
        public char value { get; set; }
        public Dictionary<char, int> possibleValues { get; set; }

        public BoardTile(char value,char minValue,int dimension)
        {
            this.value = value;
            possibleValues = new Dictionary<char, int>();
            char lastValue = (char)(minValue + dimension - 1);
            for (char c = minValue; c <= lastValue; c++)
            {
                possibleValues.Add(c, 1);
            }
        }
    }
}
