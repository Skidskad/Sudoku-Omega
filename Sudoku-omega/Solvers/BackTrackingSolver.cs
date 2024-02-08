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
        public Iboard Board { get; set; }
        public BackTrackingSolver(Iboard board)
        {
            this.Board = board;
            for (int i = 0; i < board.Dimension; i++)
                for (int j = 0; j < board.Dimension; j++)
                {
                    if (this.Board.GetTile(i, j).Value != board.EmptyTile)
                    {
                        UpdatePossibleValues(i, j, 0);
                    }
                }
        }

        private void UpdatePossibleValues(int row, int col, int presenceIndicator)
        {
            int subSquareStartRow = (int)(row / Board.SubSquareDimension) * Board.SubSquareDimension;
            int subSquareStartCol = (int)(col / Board.SubSquareDimension) * Board.SubSquareDimension;
            char updatedValue = Board.GetTile(row, col).Value;
            BoardTile tile;

            for (int i = subSquareStartRow; i < subSquareStartRow + Board.SubSquareDimension; i++)
            {
                for (int j = subSquareStartCol; j < subSquareStartCol + Board.SubSquareDimension; j++)
                {
                    tile = Board.GetTile(i, j);
                    if (tile.Value == Board.EmptyTile)
                    {
                        Board.GetTile(i, j).PossibleValues[updatedValue] = presenceIndicator;
                    }
                }
            }
            for (int j = 0; j < Board.Dimension; j++)
            {
                tile = Board.GetTile(row, j);
                if (tile.Value == Board.EmptyTile)
                {
                    Board.GetTile(row, j).PossibleValues[updatedValue] = presenceIndicator;
                }
            }

            for (int i = 0; i < Board.Dimension; i++)
            {
                tile = Board.GetTile(i, col);
                if (tile.Value == Board.EmptyTile)
                {
                    Board.GetTile(i, col).PossibleValues[updatedValue] = presenceIndicator;
                }
            }

        }

        public String Solve()
        {
            if (SolveSudokuReq(FindLeastPossibleValues())) 
            {
                print();
                return ConvertMatrixToString();
            }
            else
                throw new BoardUnsolvableException();
        }

        private bool SolveSudokuReq((int ,int )location)
        {
            if (location.Item1 == -1 && location.Item2 == -1)
                return true;
            BoardTile tile = Board.GetTile(location.Item1, location.Item2);
            foreach (KeyValuePair<char, int> kvp in Board.GetTile(location.Item1, location.Item2).PossibleValues)
            {
                if (kvp.Value == 1)
                {
                    if (Board.IsSafe(location.Item1, location.Item2, kvp.Key))
                    {
                        tile.Value = kvp.Key;
                        UpdatePossibleValues(location.Item1, location.Item2,0);
                        if (SolveSudokuReq(FindLeastPossibleValues()))
                            return true;
                        UpdatePossibleValues(location.Item1, location.Item2, 1);
                        tile.Value = Board.EmptyTile;
                    }
                }
            }
            return false;
        }

        public (int, int) FindLeastPossibleValues()
        {
            int minPossibleValues = int.MaxValue;
            int possibleValuesCount;
            (int, int) location = (-1, -1); 
            BoardTile tile;
            for (int i = 0; i < Board.Dimension; i++)
            {
                for (int j = 0; j < Board.Dimension; j++)
                {
                    tile=Board.GetTile(i, j);
                    if(tile.Value == Board.EmptyTile)
                    {
                        possibleValuesCount = tile.PossibleValues.Count(pv => pv.Value == 1);
                        if (possibleValuesCount < minPossibleValues)
                        {
                            minPossibleValues = possibleValuesCount;
                            location = (i, j);
                        }
                    }
                }
            }

            return location; 
        }

        private void print()
        {
            for (int i = 0; i < Board.Dimension; i++)
            {
                for (int j = 0; j < Board.Dimension; j++)
                    Console.Write(Board.GetTile(i, j).Value + " ");
                Console.WriteLine();
            }
        }
        public string ConvertMatrixToString()
        {
            var result = new StringBuilder();

            for (int i = 0; i < Board.Dimension; i++) 
            {
                for (int j = 0; j < Board.Dimension; j++) 
                {
                    result.Append(Board.GetTile(i, j).Value);
                }
            }

            return result.ToString();
        }
    }
}
