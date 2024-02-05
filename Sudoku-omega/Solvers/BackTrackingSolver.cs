using Sudoku_omega.CustomExceptions;
using Sudoku_omega.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.Solvers
{
    internal class BackTrackingSolver : Isolver
    {
        public Iboard board { get; set; }

        public BackTrackingSolver(Iboard board)
        {
            this.board = board;
            for (int i = 0; i < board.dimension; i++)
                for (int j = 0; j < board.dimension; j++)
                {
                    if (this.board.getTile(i, j).value != board.emptyTile)
                    {
                        updatePossibleValues(i, j, 0);
                    }
                }
        }

        private void updatePossibleValues(int row, int col, int presenceIndicator)
        {
            int subSquareStartRow = (int)(row / board.subSquareDimension) * board.subSquareDimension;
            int subSquareStartCol = (int)(col / board.subSquareDimension) * board.subSquareDimension;
            char updatedValue = board.getTile(row, col).value;
            char tileValue;
            // go over the tiles subSquare and remove non '0' values found from the tile possibleValues

            for (int i = subSquareStartRow; i < subSquareStartRow + board.subSquareDimension; i++)
            {
                for (int j = subSquareStartCol; j < subSquareStartCol + board.subSquareDimension; j++)
                {
                    tileValue = board.getTile(i, j).value;
                    if (tileValue == board.emptyTile)
                    {
                        board.getTile(i, j).possibleValues[updatedValue] = presenceIndicator;
                    }
                }
            }
            // go over the entire row and remove non '0' values found from the tile possibleValues
            for (int j = 0; j < board.dimension; j++)
            {
                tileValue = board.getTile(row, j).value;
                if (tileValue == board.emptyTile)
                {
                    board.getTile(row, j).possibleValues[updatedValue] = presenceIndicator;
                }
            }

            // Go over the entire column and remove non '0' values found from the tile possibleValues
            for (int i = 0; i < board.dimension; i++)
            {
                tileValue = board.getTile(i, col).value;
                if (tileValue == board.emptyTile)
                {
                    board.getTile(i, col).possibleValues[updatedValue] = presenceIndicator;
                }
            }

        }

        public void solve()
        {
            if (solveSudokuReq(0, 0))
            {
                print();
            }
            else
                throw new BoardUnsolvableException();
        }

        private bool solveSudokuReq(int row,
                         int col)
        {

            if (row == board.dimension - 1 && col == board.dimension)
                return true;

            if (col == board.dimension)
            {
                row++;
                col = 0;
            }

            if (board.getTile(row, col).value != board.emptyTile)
                return solveSudokuReq(row, col + 1);

            foreach (KeyValuePair<char, int> kvp in board.getTile(row, col).possibleValues)
            {
                char character = kvp.Key;
                int presence = kvp.Value;
                if (presence == 1)
                {
                    if (board.isSafe(row, col, character))
                    {
                        board.getTile(row, col).value = character;
                        if (solveSudokuReq(row, col + 1))
                            return true;
                        board.getTile(row, col).value = board.emptyTile;
                    }
                }
            }
            return false;
        }

        private void print()
        {
            for (int i = 0; i < board.dimension; i++)
            {
                for (int j = 0; j < board.dimension; j++)
                    Console.Write(board.getTile(i, j).value + " ");
                Console.WriteLine();
            }
        }
    }
}
