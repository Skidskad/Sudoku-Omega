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
        /// <summary>
        /// a generic board object for representing a sudoku board
        /// board is represented by a 2d matrix
        /// size is customizable and is determined by length of input
        /// minimun filling value is also customizable (1 for defualt boards)
        /// rest of filling values are dictated by the dimensions of the board
        /// </summary>

        public char EmptyTile { get; set; } = '0';
        public char MinValue { get; set; }
        public BoardTile[,] tiles;
        public int Dimension { get; set; }
        public int SubSquareDimension { get; set; }

        public MatrixBoard(int inputLength, char minValue)
        {
            double sqrt = Math.Sqrt(inputLength);
            if (sqrt % 1 != 0)
                throw new WrongBoardInputException("Input length does not form a square board.");
            if (Math.Sqrt(sqrt) % 1 != 0)
                throw new WrongBoardInputException("Input length cannot be used to divide board into subSquare regions.");
            if (sqrt > 25)
                throw new WrongBoardInputException("Input for board is too long , max size for a board is 25x25.");
            Dimension = (int)sqrt;
            this.MinValue = minValue;
            //checking if there are enough ascii values in the ascii table to represent the board
            if (Dimension > (127 - (int)MinValue + 1))
                throw new WrongBoardInputException("not enough chars " +
                    "availabe to create a board with MinValue : " + MinValue +
                    "\n and dimensions :" + Dimension + "*" + Dimension);
            SubSquareDimension = (int)Math.Sqrt(Dimension);
            tiles = new BoardTile[Dimension, Dimension];
            for (int i = 0; i < Dimension; i++)
                for (int j = 0; j < Dimension; j++)
                    tiles[i, j] = new BoardTile(EmptyTile, this);
        }

        public void BuildSudokuBoard(string input)
        {
            // method validates input for a sudoku board and initializes it
            char inputChr;
            for (int i = 0; i < Dimension; i++)
                for (int j = 0; j < Dimension; j++)
                {
                    inputChr = input[i * Dimension + j];
                    if (inputChr != EmptyTile)
                    {
                        if (inputChr < MinValue
                        || inputChr > MinValue + Dimension - 1)
                            throw new WrongBoardInputException("Input contains invalid characters in relation " +
                                "to the inputs dimensions and minimun value .");
                        if (!IsSafe(i, j, input[i * Dimension + j]))
                            throw new BoardUnsolvableException();
                        tiles[i, j] = new BoardTile(inputChr, this);
                    }
                }
            AddRelatives();
        }
        private void AddRelatives()
        {
            for (int i = 0; i < Dimension; i++)
                for (int j = 0; j < Dimension; j++)
                    AddRelativesForOne(i, j);
        }
        private void AddRelativesForOne(int row, int col)
        {
            int subSquareStartRow = (int)(row / SubSquareDimension) * SubSquareDimension;
            int subSquareStartCol = (int)(col / SubSquareDimension) * SubSquareDimension;
            BoardTile tile = tiles[row, col];
            List<BoardTile> related = tile.RelatedTiles;
            for (int i = subSquareStartRow; i < subSquareStartRow + SubSquareDimension; i++)
                for (int j = subSquareStartCol; j < subSquareStartCol + SubSquareDimension; j++)
                {
                    if (!related.Contains(tiles[i, j]))
                        related.Add(tiles[i, j]);
                }
            for (int j = 0; j < Dimension; j++)
                if (!related.Contains(tiles[row, j]))
                    related.Add(tiles[row, j]);
            for (int i = 0; i < Dimension; i++)
                if (!related.Contains(tiles[i, col]))
                    related.Add(tiles[i, col]);
            related.Remove(tile);
        }
        public BoardTile GetTile(int row, int col)
        {
            return tiles[row, col];
        }
        public bool IsSafe(int row, int col,
                    char value)
        {

            for (int x = 0; x < Dimension; x++)
                if (tiles[row, x].Value == value)
                    return false;

            for (int x = 0; x < Dimension; x++)
                if (tiles[x, col].Value == value)
                    return false;


            int subSquareStartRow = (int)(row / SubSquareDimension) * SubSquareDimension;
            int subSquareStartCol = (int)(col / SubSquareDimension) * SubSquareDimension;

            for (int i = subSquareStartRow; i < subSquareStartRow + SubSquareDimension; i++)
                for (int j = subSquareStartCol; j < subSquareStartCol + SubSquareDimension; j++)
                    if (tiles[i, j].Value == value)
                        return false;

            return true;
        }
        public override string ToString()
        {
            var boardPrint = new StringBuilder();
            for (int i = 0; i < Dimension; i++)
            {
                for (int j = 0; j < Dimension; j++)
                    boardPrint.Append(tiles[i, j].Value + " ");
                if (i < Dimension - 1)
                    boardPrint.Append('\n');
            }
            return boardPrint.ToString();
        }
    }
}