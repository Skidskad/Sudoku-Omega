using Sudoku_omega.CustomExceptions;
using Sudoku_omega.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.BoardRepresentations
{
    public class MatrixBoard : Iboard
    {
        /// <summary>
        /// a generic board object that implements the IBoard interface
        /// for representing a sudoku board
        /// board is represented by a 2d matrix
        /// size is customizable and is determined by length of input
        /// minimun filling value is also customizable (1 for defualt boards)
        /// rest of filling values are dictated by the dimensions of the board
        /// </summary>

        public char EmptyTile { get; set; }
        public char MinValue { get; set; }
        public BoardTile[,] tiles;
        public int Dimension { get; set; }
        public int SubSquareDimension { get; set; }

        /// <summary>
        /// constructor for a MatrixBoard , the method will recieve the amount of characters 
        /// the board is supposed to hold and its minimum value .
        /// the method will check if the amount of characters is possible to build a board from 
        /// based on the stracture of a sudoku board and if there are enough possible values for
        /// the board starting from the minValue and to a total of sqrt(inputLength) possible values 
        /// </summary>
        /// <param name="inputLength"> the amount of characters
        /// the board is suppsed to hold </param>
        /// <param name="minValue"> the minimum possible value for the board </param>
        /// <exception cref="WrongBoardInputException"> an exception indicating a wrong input for the board
        /// , will be thrown if building a sudoku board based on the given parameters is impossible </exception>
        public MatrixBoard(int inputLength, char minValue)
        {
            double sqrt = Math.Sqrt(inputLength);
            if (inputLength == 0)
                throw new WrongBoardInputException("no input");
            if (sqrt % 1 != 0)
                throw new WrongBoardInputException("Input length does not form a square board.");
            if (Math.Sqrt(sqrt) % 1 != 0)
                throw new WrongBoardInputException("Input length cannot be used to divide board into subSquare regions.");
            if (sqrt > 25)
                throw new WrongBoardInputException("Input for board is too long , max size for a board is 25x25.");
            Dimension = (int)sqrt;
            this.MinValue = minValue;
            EmptyTile = (char)((int)minValue-1);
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

        /// <summary>
        /// method for populating the built board based on the characters in the users
        /// input string 
        /// </summary>
        /// <param name="input"> the users input string </param>
        /// <exception cref="WrongBoardInputException"> will be thrown in case the input contains
        /// invalid characters based on its length an the minValue </exception>
        /// <exception cref="BoardUnsolvableException"> will be thrown in case the input goes against 
        /// the rules of sudoku (more than one of the same value in a row , col , block ) </exception>
        public void BuildSudokuBoard(string input)
        {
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
                                "to the inputs dimensions and minimun value.");
                        if (!IsSafe(i, j, input[i * Dimension + j]))
                            throw new BoardUnsolvableException();
                        tiles[i, j] = new BoardTile(inputChr, this);
                    }
                }
        }
        /// <summary>
        /// method itrated through the locations on the board and calls AddRelativesForOne()
        /// for each location.
        /// </summary>
        public void AddRelatives()
        {
            for (int i = 0; i < Dimension; i++)
                for (int j = 0; j < Dimension; j++)
                    AddRelativesForOne(i, j);
        }
        /// <summary>
        /// methods recieves a location on the board and adds 
        /// all the related tiles to the RelatedTiles collection of
        /// the tile in the given location
        /// </summary>
        /// <param name="row"> row on the board of a certain tile </param>
        /// <param name="col"> column on the board of a certain tile </param>
        private void AddRelativesForOne(int row, int col)
        {
            int subSquareStartRow = (int)(row / SubSquareDimension) * SubSquareDimension;
            int subSquareStartCol = (int)(col / SubSquareDimension) * SubSquareDimension;
            BoardTile tile = tiles[row, col];
            List<BoardTile> related = tile.RelatedTiles;
            for (int i = subSquareStartRow; i < subSquareStartRow + SubSquareDimension; i++)
                for (int j = subSquareStartCol; j < subSquareStartCol + SubSquareDimension; j++)
                    if (!related.Contains(tiles[i, j]) && tiles[i,j].Value == EmptyTile)
                        related.Add(tiles[i, j]);
            for (int j = 0; j < Dimension; j++)
                if (!related.Contains(tiles[row, j]) && tiles[row, j].Value == EmptyTile)
                    related.Add(tiles[row, j]);
            for (int i = 0; i < Dimension; i++)
                if (!related.Contains(tiles[i, col]) && tiles[i, col].Value == EmptyTile)
                    related.Add(tiles[i, col]);
            related.Remove(tile);
        }
        /// <summary>
        /// method retrieves a tile in a certain location on the board
        /// (for out of class use)
        /// </summary>
        /// <param name="row"> row on the board of a certain tile </param>
        /// <param name="col"> column on the board of a certain tile</param>
        /// <returns> the tile in the given location </returns>
        public BoardTile GetTile(int row, int col)
        {
            return tiles[row, col];
        }

        /// <summary>
        /// method checks if placing a value for a tile in a certain location 
        /// on the board alligns with the rules of sudoku
        /// </summary>
        /// <param name="row"> row of the tile </param>
        /// <param name="col"> column of the tile </param>
        /// <param name="value"> value intended for inserting into the tile </param>
        /// <returns> true if setting the value for the tile is possible according to sudoku rules ,
        /// false otherwise </returns>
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

        /// <summary>
        /// methods creates a string representing the board in its actual board form 
        /// </summary>
        /// <returns>  a string representing the board in its actual board form </returns>
        public override string ToString()
        {
            var boardPrint = new StringBuilder();
            string blockBorder = "+"+ string.Concat(Enumerable.Repeat("-", SubSquareDimension*3));
            string horizontalBorder = string.Concat(Enumerable.Repeat(blockBorder, SubSquareDimension))+"+";

            string verticalBorder = "|";

            for (int i = 0; i < Dimension; i++)
            {
                if (i % SubSquareDimension == 0)
                    boardPrint.Append(horizontalBorder+"\n");

                for (int j = 0; j < Dimension; j++)
                {
                    if (j % SubSquareDimension == 0)
                        boardPrint.Append(verticalBorder);
                    boardPrint.Append($" {tiles[i, j].Value.ToString()} ");
                }
                boardPrint.Append(verticalBorder+"\n");
            }
            boardPrint.Append(horizontalBorder+"\n");

            return boardPrint.ToString();
        }
    }
}