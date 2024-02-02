using Sudoku_omega.CustomExceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega
{
    internal class Board
    {
        // a generic board object 
        // size is customizable and is determined by length of input
        // minimun filling value is also customizable (1 for defualt boards)
        // rest of filling values are dictated by the dimensions of the board 

        public static char emptyTile = '0';
        public char minValue { get; private set; }
        public BoardTile[,] tiles;
        public int dimension { get; private set; }
        public int subSquareDimension { get; private set; }

        public Board(string input, char minValue)
        {
            double sqrt = Math.Sqrt(input.Length);
            if (sqrt % 1 != 0)
                throw new WrongBoardInputException("Input length does not form a square board.");
            if (Math.Sqrt(sqrt) % 1 != 0)
                throw new WrongBoardInputException("Input length cannot be used to divide board into subSquare regions.");
            if (sqrt > 25)
                throw new WrongBoardInputException("Input for board is too long , max size for a board is 25x25.");
            dimension = (int)sqrt;
            subSquareDimension = (int)Math.Sqrt(dimension);
            tiles = new BoardTile[dimension, dimension];
            this.minValue = minValue;
            ValidateAndInitialize(input);
        }

        public void ValidateAndInitialize(string input)
        {
            // method validates input for a sudoku board and initializes it
            char inputChr;
            for (int i = 0; i < dimension; i++)
                for (int j = 0; j < dimension; j++)
                {
                    inputChr = input[i * dimension + j];
                    if ((inputChr < minValue
                        || inputChr > minValue + dimension-1)
                        && inputChr!=emptyTile)
                        throw new WrongBoardInputException("Input contains invalid characters in relation to the inputs dimensions and minimun value .");
                    tiles[i,j] = new BoardTile(input[i * dimension + j]);
                }
        }
    }
}

