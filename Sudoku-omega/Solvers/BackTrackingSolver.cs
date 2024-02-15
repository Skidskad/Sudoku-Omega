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
        public List<(int, int)>EmptyPositions { get; set; }
        public BackTrackingSolver(Iboard board)
        {
            this.Board = board;
            EmptyPositions = new List<(int, int)>();
            for (int i = 0; i < board.Dimension; i++)
                for (int j = 0; j < board.Dimension; j++)
                {
                    if (this.Board.GetTile(i, j).Value != board.EmptyTile)
                    {
                        RemovePossibleValues(i, j);
                    }
                    else
                        EmptyPositions.Add((i, j));
                }
        }
        private List<(int , int)>RemovePossibleValues(int row, int col)
        {
            int subSquareStartRow = (int)(row / Board.SubSquareDimension) * Board.SubSquareDimension;
            int subSquareStartCol = (int)(col / Board.SubSquareDimension) * Board.SubSquareDimension;
            char updatedValue = Board.GetTile(row, col).Value;
            List<(int ,int)> posRemoved= new List<(int ,int)>();    
            BoardTile tile;
            for (int i = subSquareStartRow; i < subSquareStartRow + Board.SubSquareDimension; i++)
            {
                for (int j = subSquareStartCol; j < subSquareStartCol + Board.SubSquareDimension; j++)
                {
                    tile = Board.GetTile(i, j);
                    if (tile.Value == Board.EmptyTile && tile.PossibleValues.Contains(updatedValue))
                    {
                        tile.PossibleValues.Remove(updatedValue);
                        posRemoved.Add((i, j));
                    }
                }
            }
            for (int j = 0; j < Board.Dimension; j++)
            {
                tile = Board.GetTile(row, j);
                if (tile.Value == Board.EmptyTile && tile.PossibleValues.Contains(updatedValue))
                {
                    tile.PossibleValues.Remove(updatedValue);
                    posRemoved.Add((row, j));
                }
            }

            for (int i = 0; i < Board.Dimension; i++)
            {
                tile = Board.GetTile(i, col);
                if (tile.Value == Board.EmptyTile && tile.PossibleValues.Contains(updatedValue))
                {
                    tile.PossibleValues.Remove(updatedValue);
                    posRemoved.Add((i, col));
                }
            }
            return posRemoved;
        }

        private void RetrieveRemovedPossibilitys(List<(int, int)> posRemoved , char updatedValue)
        {
            BoardTile tile;
            foreach ((int row, int col) in posRemoved)
            {
                tile = Board.GetTile(row, col);
                tile.PossibleValues.Add(updatedValue);
            }
        }

        private /*Dictionary<BoardTile, List<(int, int)>>*/ void CheckSingles((int , int)location)
        {
           
        }

        private void CheckNakedPairs()
        {
            CheckRows();
            CheckCols();
            //CheckBlocks();
        }

        // helper methods for CheckNakedPairs
        private void CheckRows()
        {
            for (int row = 0; row < Board.Dimension; row++)
            {

                Dictionary<(char, char), List<(int, int)>> pairsLocations = new Dictionary<(char, char), List<(int, int)>>();

                for (int col = 0; col < Board.Dimension; col++)
                {
                    if (Board.GetTile(row, col).Value == Board.EmptyTile && Board.GetTile(row, col).PossibleValues.Count == 2)
                    {
                        var possibleValues = Board.GetTile(row, col).PossibleValues.OrderBy(v => v).ToList();
                        var pair = (possibleValues.ElementAt(0), possibleValues.ElementAt(1));
                        if (!pairsLocations.ContainsKey(pair))
                        {
                            pairsLocations[pair] = new List<(int, int)>();
                        }
                        pairsLocations[pair].Add((row, col));
                    }
                }

                foreach (var pair in pairsLocations)
                {
                    if (pair.Value.Count == 2)
                    {
                        for (int col = 0; col < Board.Dimension; col++)
                        {
                            if (!pair.Value.Contains((row, col)))
                            {
                                Board.GetTile(row, col).PossibleValues.Remove(pair.Key.Item1);
                                Board.GetTile(row, col).PossibleValues.Remove(pair.Key.Item2);
                            }
                        }
                    }
                }
            }
        }

        private void CheckCols()
        {
            for (int col = 0; col < Board.Dimension; col++)
            {

                Dictionary<(char, char), List<(int, int)>> pairsLocations = new Dictionary<(char, char), List<(int, int)>>();
                BoardTile tile;
                for (int row = 0; row < Board.Dimension; row++)
                {
                    tile = Board.GetTile(row, col);
                    if (tile.Value == Board.EmptyTile && tile.PossibleValues.Count == 2)
                    {
                        var possibleValues = tile.PossibleValues.OrderBy(v => v).ToList();
                        var pair = (possibleValues.ElementAt(0), possibleValues.ElementAt(1));
                        if (!pairsLocations.ContainsKey(pair))
                        {
                            pairsLocations[pair] = new List<(int, int)>();
                        }
                        pairsLocations[pair].Add((row, col));
                    }
                }

                foreach (var pair in pairsLocations)
                {
                    if (pair.Value.Count == 2)
                    {
                        for (int row = 0; row < Board.Dimension; row++)
                        {
                            if (!pair.Value.Contains((row, col)))
                            {
                                Board.GetTile(row, col).PossibleValues.Remove(pair.Key.Item1);
                                Board.GetTile(row, col).PossibleValues.Remove(pair.Key.Item2);
                            }
                        }
                    }
                }
            }
        }

        public void CheckBlocks()
        {
            
            for (int blockRow = 0; blockRow < Board.Dimension; blockRow += Board.SubSquareDimension)
            {
                for (int blockCol = 0; blockCol < Board.Dimension; blockCol += Board.SubSquareDimension)
                {
                    
                    Dictionary<(char, char), List<(int, int)>> pairsLocations = 
                        new Dictionary<(char, char), List<(int, int)>>();

                    // Iterate over tiles within the current block
                    for (int row = blockRow; row < blockRow + Board.SubSquareDimension; row++)
                    {
                        for (int col = blockCol; col < blockCol + Board.SubSquareDimension; col++)
                        {
                            BoardTile tile = Board.GetTile(row, col);
                            if (tile.Value == Board.EmptyTile && tile.PossibleValues.Count == 2)
                            {
                                var possibleValues = tile.PossibleValues.OrderBy(v => v).ToList();
                                var pair = (possibleValues[0], possibleValues[1]);
                                if (!pairsLocations.ContainsKey(pair))
                                {
                                    pairsLocations[pair] = new List<(int, int)>();
                                }
                                pairsLocations[pair].Add((row, col));
                            }
                        }
                    }

                    foreach (var pair in pairsLocations)
                    {
                        if (pair.Value.Count == 2) 
                        {
                            for (int row = blockRow; row < blockRow + Board.SubSquareDimension; row++)
                            {
                                for (int col = blockCol; col < blockCol + Board.SubSquareDimension; col++)
                                {
                                    Board.GetTile(row, col).PossibleValues.Remove(pair.Key.Item1);
                                    Board.GetTile(row, col).PossibleValues.Remove(pair.Key.Item2);
                                }
                            }
                        }
                    }
                }
            }
        }

        public String Solve()
        {
           //CheckNakedPairs();
           //CheckSingles();
            if (SolveSudokuReq(FindLeastPossibleValues()))
            {
                return ConvertMatrixToString();
            }
            else
                throw new BoardUnsolvableException();
        }

        private bool SolveSudokuReq((int, int) location)
        {
            if (location.Item1 == -1 && location.Item2 == -1)
                return true;
            //Dictionary<BoardTile, List<(int, int)>> removedSingles = CheckSingles();
            BoardTile tile = Board.GetTile(location.Item1, location.Item2);
            EmptyPositions.Remove(location);
            foreach (char value in tile.PossibleValues)
            {
                    tile.Value = value;
                    List<(int , int)>posRemoved = RemovePossibleValues(location.Item1, location.Item2);
                    if (SolveSudokuReq(FindLeastPossibleValues()))
                        return true;
                    RetrieveRemovedPossibilitys(posRemoved, value);
                    tile.Value = Board.EmptyTile;
            }
            EmptyPositions.Add(location);
            //foreach (var entry in removedSingles)
            // {
            //  RetrieveRemovedValues(entry.Value, entry.Key.Value);
            // entry.Key.Value = Board.EmptyTile;
            //}
            return false;
        }

        public (int, int) FindLeastPossibleValues()
        {
            int minPossibleValues = int.MaxValue;
            int possibleValuesCount;
            (int, int) location = (-1, -1);
            BoardTile tile;
            foreach ((int, int) position in EmptyPositions)
            {
                tile = Board.GetTile(position.Item1, position.Item2);
                    possibleValuesCount = tile.PossibleValues.Count;
                    if (possibleValuesCount < minPossibleValues)
                    {
                        minPossibleValues = possibleValuesCount;
                        location = (position.Item1, position.Item2);
                    }
            }
            return location;
        }
        private String toString()
        {
            var boardPrint = new StringBuilder();
            for (int i = 0; i < Board.Dimension; i++)
            {
                for (int j = 0; j < Board.Dimension; j++)
                    boardPrint.Append(Board.GetTile(i, j).Value + " ");
                boardPrint.Append('\n');
            }
            return boardPrint.ToString();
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