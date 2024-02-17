using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Sudoku_omega.Interfaces;

namespace Sudoku_omega
{
    /// <summary>
    /// object represents a tile in a soduko board
    /// it contains its current value , a collection of the possible values 
    /// it can logically have according to the given board and a 
    /// collection of its related tiles on the board
    /// </summary>
    internal class BoardTile
    {
        public char Value { get; set; }
        public HashSet<char> PossibleValues { get; set; }
        public List<BoardTile> RelatedTiles { get; set; }

        /// <summary>
        /// constructor of a BoardTile
        /// </summary>
        /// <param name="value"> value for the tile </param>
        /// <param name="board"> the board to which the tile belongs to ,
        /// the tiles possible values will be initiallized based on the boards properties </param>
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