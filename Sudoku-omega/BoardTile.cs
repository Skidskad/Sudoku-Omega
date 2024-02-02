using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega
{
    internal class BoardTile
    {
        // object represents a tile in a soduko board
        // it contains its current value and a list of the possible values 
        // it can logically have according to the given board
        private char value { get; set; }
        private List<char> PossibleValues { get; set; }

        public BoardTile(char value)
        {
            this.value = value;
            PossibleValues = new List<char>();
        }
    }
}
