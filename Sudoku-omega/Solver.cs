using Sudoku_omega.CustomExceptions;
using System;
using System.Collections.Generic;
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
                    if (board.tiles[i, j].value == Board.emptyTile)
                    {
                        insertPossibleValues(i, j);
                        if (board.tiles[i, j].PossibleValues.Count == 0)
                            throw new BoardUnsolvableException();
                    }
                }
        }

        private void insertPossibleValues(int row , int col )
        {
            // first add all the possible values of the board

            for (char value = board.minValue; value < (char)(board.minValue + board.dimension); value++)
            {
                board.tiles[row,col].PossibleValues.Add(value);
            }

            int subSquareStartRow = (int)(row / board.subSquareDimension) * board.subSquareDimension;
            int subSquareStartCol = (int)(col / board.subSquareDimension) * board.subSquareDimension;

            // go over the tiles subSquare and remove non '0' values found from the tile possibleValues

            for (int i = subSquareStartRow; i < subSquareStartRow + board.subSquareDimension; i++)
            {
                for (int j = subSquareStartCol; j < subSquareStartCol + board.subSquareDimension; j++)
                {
                    char tileValue = board.tiles[i,j].value;
                    if (tileValue != Board.emptyTile)
                    {
                        board.tiles[row,col].PossibleValues.Remove(tileValue);
                    }
                }
            }
            // go over the entire row and remove non '0' values found from the tile possibleValues
            for (int j = 0; j < board.dimension; j++)
            {
                char tileValue = board.tiles[row,j].value;
                if (tileValue != Board.emptyTile)
                {
                    board.tiles[row,col].PossibleValues.Remove(tileValue);
                }
            }

            // Go over the entire column and remove non '0' values found from the tile possibleValues
            for (int i = 0; i < board.dimension; i++)
            {
                char tileValue = board.tiles[i,col].value;
                if (tileValue != Board.emptyTile)
                {
                    board.tiles[row,col].PossibleValues.Remove(tileValue);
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

            foreach (char character in board.tiles[row,col].PossibleValues)
            {

                if (isSafe( row, col, character))
                {

                    board.tiles[row,col].value = character;

                    if (solveSudokuReq(row, col + 1))
                        return true;
                }

                board.tiles[row,col].value = '0';
            }
            return false;
        }
        private bool isSafe(int row, int col,
                     char value)
        {

            for (int x = 0; x <board.dimension; x++)
                if (board.tiles[row,x].value == value)
                    return false;

            for (int x = 0; x < board.dimension; x++)
                if (board.tiles[x,col].value == value)
                    return false;


            int startRow = (int)(row / board.subSquareDimension) * board.subSquareDimension
                , startCol = (int)(col / board.subSquareDimension) * board.subSquareDimension;

            for (int i = 0; i < board.subSquareDimension; i++)
                for (int j = 0; j < board.subSquareDimension; j++)
                    if (board.tiles[i + startRow, j + startCol].value == value)
                        return false;

            return true;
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
