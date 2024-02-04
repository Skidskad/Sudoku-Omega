using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.Interfaces
{
    internal interface Iboard
    {
        char emptyTile { get; set; }
        char minValue { get; set; }
        int dimension { get; set; }
        int subSquareDimension { get; set; }
        BoardTile getTile(int row, int col);
        void buildSudokuBoard(string input);
        bool isSafe(int row, int col,
                    char value);
    }
}
