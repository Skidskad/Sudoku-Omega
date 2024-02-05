using Sudoku_omega.CustomExceptions;
using Sudoku_omega.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.BoardRepresentations
{
    internal class MatrixBoard : Iboard
    {
        // a generic board object 
        // size is customizable and is determined by length of input
        // minimun filling value is also customizable (1 for defualt boards)
        // rest of filling values are dictated by the dimensions of the board 

        public char emptyTile { get; set; }
        public char minValue { get; set; }
        public BoardTile[,] tiles;
        public int dimension { get; set; }
        public int subSquareDimension { get; set; }

        public MatrixBoard(string input, char minValue)
        {
            double sqrt = Math.Sqrt(input.Length);
            if (sqrt % 1 != 0)
                throw new WrongBoardInputException("Input length does not form a square board.");
            if (Math.Sqrt(sqrt) % 1 != 0)
                throw new WrongBoardInputException("Input length cannot be used to divide board into subSquare regions.");
            if (sqrt > 25)
                throw new WrongBoardInputException("Input for board is too long , max size for a board is 25x25.");
            dimension = (int)sqrt;
            this.minValue = minValue;
            subSquareDimension = (int)Math.Sqrt(dimension);
            emptyTile = '0';
            tiles = new BoardTile[dimension, dimension];
            for (int i = 0; i < dimension; i++)
                for (int j = 0; j < dimension; j++)
                    tiles[i, j] = new BoardTile('0', minValue, dimension);
        }

        public void buildSudokuBoard(string input)
        {
            // method validates input for a sudoku board and initializes it
            char inputChr;
            for (int i = 0; i < dimension; i++)
                for (int j = 0; j < dimension; j++)
                {
                    inputChr = input[i * dimension + j];
                    if (inputChr != emptyTile)
                    {
                        if (inputChr < minValue
                        || inputChr > minValue + dimension - 1)
                            throw new WrongBoardInputException("Input contains invalid characters in relation " +
                                "to the inputs dimensions and minimun value .");
                        if (!isSafe(i, j, input[i * dimension + j]))
                            throw new BoardUnsolvableException();
                        tiles[i, j] = new BoardTile(inputChr, minValue, dimension);
                    }
                }
        }
        public BoardTile getTile(int row, int col)
        {
            return tiles[row, col];
        }
        public bool isSafe(int row, int col,
                    char value)
        {

            for (int x = 0; x < dimension; x++)
                if (tiles[row, x].value == value)
                    return false;

            for (int x = 0; x < dimension; x++)
                if (tiles[x, col].value == value)
                    return false;


            int subSquareStartRow = (int)(row / subSquareDimension) * subSquareDimension;
            int subSquareStartCol = (int)(col / subSquareDimension) * subSquareDimension;

            for (int i = subSquareStartRow; i < subSquareStartRow + subSquareDimension; i++)
                for (int j = subSquareStartCol; j < subSquareStartCol + subSquareDimension; j++)
                    if (tiles[i , j ].value == value)
                        return false;

            return true;
        }
    }
}
