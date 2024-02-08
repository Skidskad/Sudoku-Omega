using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Sudoku_omega.Interfaces;

namespace Sudoku_omega
{
    internal class BoardTile : ICloneable
    {
        // object represents a tile in a soduko board
        // it contains its current value and a dictionary of the possible values 
        // it can logically have according to the given board
        public char Value { get; set; }
        public Dictionary<char, int> PossibleValues { get; set; }

        public Iboard board {get; set;}

        public BoardTile(char value, Iboard board)
        {
            this.Value = value;
            this.board = board;
            PossibleValues = new Dictionary<char, int>();
            char lastValue = (char)(board.MinValue + board.Dimension - 1);
            for (char c = board.MinValue; c <= lastValue; c++)
            {
                PossibleValues.Add(c, 1);
            }
        }

        public object Clone()
        {
            BoardTile clone = new BoardTile(this.Value,board);
            clone.PossibleValues = new Dictionary<char, int>(this.PossibleValues);

            return clone;
        }
    }
}