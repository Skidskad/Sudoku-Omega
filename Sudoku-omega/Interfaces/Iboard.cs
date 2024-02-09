using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.Interfaces
{
    internal interface Iboard
    {
        /// <summary>
        /// * interface for a class representing a sudoku board
        /// * emptyTile - char representing an empty tile
        /// * minValue - char representing the smallest (in ascii terms) char the board can contain
        /// * dimension - dimension of the board (9 for a 9x9 board)
        /// * subSquareDimension - dimension of a subSquare on the board (square root of dimension - calculated field)
        /// * buildSudokuBoard - method for inserting the value from the input and creating a representation of the board
        /// using any data stracture
        /// * is safe - method for checking if a value can be placed at a certain position
        /// (according to the rules of sudoku)
        /// </summary>

        char EmptyTile { get; set; }
        char MinValue { get; set; }
        int Dimension { get; set; }
        int SubSquareDimension { get; set; }
        BoardTile GetTile(int row, int col);
        void BuildSudokuBoard(string input);
        bool IsSafe(int row, int col,
                    char value);
        String ToString();
    }
}
