using Sudoku_omega.CustomExceptions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega
{
    internal class Solver
    {
        private Board board;

        public Solver(String input, char minValue)
        {
            board = new Board(input, minValue); // migth throw exception
            for (int i = 0; i < board.dimension; i++)
                for (int j = 0; j < board.dimension; j++)
                {
                    if (board.tiles[i, j].value != Board.emptyTile)
                    {
                        updatePossibleValues(i, j,0);
                    }
                }
        }

        private void updatePossibleValues(int row , int col ,int presenceIndicator )
        {
            int subSquareStartRow = (int)(row / board.subSquareDimension) * board.subSquareDimension;
            int subSquareStartCol = (int)(col / board.subSquareDimension) * board.subSquareDimension;
            char updatedValue = board.tiles[row, col].value;
            char tileValue;
            // go over the tiles subSquare and remove non '0' values found from the tile possibleValues

            for (int i = subSquareStartRow; i < subSquareStartRow + board.subSquareDimension; i++)
            {
                for (int j = subSquareStartCol; j < subSquareStartCol + board.subSquareDimension; j++)
                {
                    tileValue = board.tiles[i,j].value;
                    if (tileValue == Board.emptyTile)
                    {
                        board.tiles[i,j].possibleValues[updatedValue]= presenceIndicator;
                        if (board.tiles[i, j].possibleValues.All(kvp => kvp.Value == 0))
                            throw new BoardUnsolvableException();
                    }
                }
            }
            // go over the entire row and remove non '0' values found from the tile possibleValues
            for (int j = 0; j < board.dimension; j++)
            {
                tileValue = board.tiles[row, j].value;
                if (tileValue == Board.emptyTile)
                {        
                    board.tiles[row, j].possibleValues[updatedValue] = presenceIndicator;
                    if (board.tiles[row, j].possibleValues.All(kvp => kvp.Value == 0))
                        throw new BoardUnsolvableException();
                }
            }

            // Go over the entire column and remove non '0' values found from the tile possibleValues
            for (int i = 0; i < board.dimension; i++)
            {
                tileValue = board.tiles[i,col].value;
                if (tileValue == Board.emptyTile)
                {                   
                    board.tiles[i, col].possibleValues[updatedValue] = presenceIndicator;
                    if (board.tiles[i,col].possibleValues.All(kvp => kvp.Value == 0))
                        throw new BoardUnsolvableException();
                }
            }

        }

        public void solve(String input,char minValue) 
        {
            if (solveSudokuReq(0, 0))
            {
                print();
            }
            else
                throw new BoardUnsolvableException();
        }

        private bool solveSudokuReq( int row,
                         int col)
        {

            if (row == board.dimension - 1 && col == board.dimension)
                return true;

            if (col == board.dimension)
            {
                row++;
                col = 0;
            }

            if (board.tiles[row,col].value != '0')
                return solveSudokuReq( row, col + 1);

            foreach (char character in board.tiles[row, col].possibleValues.Keys)
            {

                if (board.isSafe( row, col, character))
                {

                    board.tiles[row,col].value = character;
                    if (solveSudokuReq(row, col + 1))
                        return true;
                }

                board.tiles[row,col].value = '0';
            }
            return false;
        }

        private void restorePossibleValues(int row , int col)
        {

        }

        private void print()
        {
            for (int i = 0; i < board.dimension; i++)
            {
                for (int j = 0; j < board.dimension; j++)
                    Console.Write(board.tiles[i,j].value + " ");
                Console.WriteLine();
            }
        }
    }


}
