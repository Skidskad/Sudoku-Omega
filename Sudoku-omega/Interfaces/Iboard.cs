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
        /// </summary>

        char EmptyTile { get; set; }
        char MinValue { get; set; }
        int Dimension { get; set; }
        int SubSquareDimension { get; set; }

        /// <summary>
        /// method for recieving a certain tile based on its position on the 
        /// sudoku board
        /// </summary>
        /// <param name="row"> row of the tile </param>
        /// <param name="col"> column of the tile </param>
        /// <returns> the tile in the specified location </returns>
        BoardTile GetTile(int row, int col);

        /// <summary>
        /// after the constructor has built an empty sudoku board based on size dimensions 
        /// this method will populate the board with values based on a one line input string
        /// </summary>
        /// <param name="input"> string on which the populating process will rely on </param>
        void BuildSudokuBoard(string input);

        /// <summary>
        /// a method to add all of the related tiles of each tile 
        /// to its RelatedTiles collection
        /// </summary>
        void AddRelatives();

        /// <summary>
        /// method return a string the represents the board in its actual board form
        /// (not a one line string of its values)
        /// </summary>
        /// <returns> a string representing the board </returns>
        string ToString();
    }
}
