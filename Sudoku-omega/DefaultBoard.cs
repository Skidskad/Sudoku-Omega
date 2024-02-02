using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega
{
    internal class DefaultBoard:IBoard
    {
        public static char emptyTile = '0';
        public static char minValue = '1';
        public BoardTile[][] tiles;
        public int Dimension { get; }
        public int SubSquareDimension { get; }

        public DefaultBoard(string input)
        {
            ValidateAndInitialize(input);
        }

        public void ValidateAndInitialize(string input)
        {
            // method validates input for a sudoku board and initializes it

            double sqrt = Math.Sqrt(input.Length);
            if (sqrt % 1 != 0)
                throw new WrongBoardInputException("Input length does not form a square board.");
            if (Math.Sqrt(sqrt) % 1 != 0)
                throw new WrongBoardInputException("Input length cannot be used to divide board into subSquare regions.");
            dimension = (int)sqrt;
            subSquareDimension = (int)Math.Sqrt(dimension);
            for (int i = 0; i < dimension; i++)
                for (int j = 0; j < dimension; j++)
                {
                    if (input[i * dimension + j] < emptyTile
                        && input[i * dimension + j] > emptyTile + dimension)
                        throw new WrongBoardInputException("Input contains invalid characters in relation to the inputs dimensions .");
                    tiles[i][j] = new BoardTile(input[i * dimension + j]);
                }
        }
    }
}
