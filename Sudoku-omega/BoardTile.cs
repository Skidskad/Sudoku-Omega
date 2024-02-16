using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Sudoku_omega.Interfaces;

namespace Sudoku_omega
{
    internal class BoardTile
    {
        // object represents a tile in a soduko board
        // it contains its current value and a dictionary of the possible values 
        // it can logically have according to the given board
        public char Value { get; set; }
        public HashSet<char> PossibleValues { get; set; }
        public List<BoardTile> RelatedTiles { get; set; }
        public BoardTile(char value, Iboard board)
        {
            this.Value = value;
            PossibleValues = new HashSet<char>();
            RelatedTiles = new List<BoardTile>();
            char lastValue = (char)(board.MinValue + board.Dimension - 1);
            for (char c = board.MinValue; c <= lastValue; c++)
            {
                PossibleValues.Add(c);
            }
        }

    }
}