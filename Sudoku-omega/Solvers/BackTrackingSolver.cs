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
        public List<BoardTile> EmptyPositions { get; set; }
        public BackTrackingSolver(Iboard board)
        {
            this.Board = board;
            EmptyPositions = new List<BoardTile>();
            BoardTile tile;
            for (int i = 0; i < board.Dimension; i++)
                for (int j = 0; j < board.Dimension; j++)
                {
                    tile = Board.GetTile(i, j);
                    if (tile.Value != board.EmptyTile)
                    {
                        RemovePossibleValues(tile);
                    }
                    else
                        EmptyPositions.Add(tile);
                }
        }
        private List<BoardTile> RemovePossibleValues(BoardTile tileUpdated)
        {
            char updatedValue = tileUpdated.Value;
            List<BoardTile> posRemoved = new List<BoardTile>();
            foreach (BoardTile tile in tileUpdated.RelatedTiles)
            {
                if (tile.Value == Board.EmptyTile && tile.PossibleValues.Contains(updatedValue))
                {
                    tile.PossibleValues.Remove(updatedValue);
                    posRemoved.Add(tile);
                }
            }
            return posRemoved;
        }

        private void RetrieveRemovedPossibilitys(IEnumerable<BoardTile> posRemoved, char updatedValue)
        {
            foreach (BoardTile tile in posRemoved)
            {
                tile.PossibleValues.Add(updatedValue);
            }
        }

        public String Solve()
        {
            if (SolveSudokuReq(FindLeastPossibleValues(EmptyPositions)))
            {
                return ConvertMatrixToString();
            }
            else
                throw new BoardUnsolvableException();
        }

        private bool SolveSudokuReq(BoardTile tile)
        {
            if (tile == null)
                return true;
            EmptyPositions.Remove(tile);
            BoardTile newTile;
            foreach (char value in tile.PossibleValues)
            {
                tile.Value = value;
                List<BoardTile> posRemoved = RemovePossibleValues(tile);
                newTile = FindLeastPossibleValues(tile.RelatedTiles);
                if (newTile == null)
                    newTile = FindLeastPossibleValues(EmptyPositions);
                if (SolveSudokuReq(newTile))
                    return true;
                RetrieveRemovedPossibilitys(posRemoved, value);
                tile.Value = Board.EmptyTile;
            }
            EmptyPositions.Add(tile);
            return false;
        }

        public BoardTile FindLeastPossibleValues(List<BoardTile> forScan)
        {
            int minPossibleValues = int.MaxValue;
            int possibleValuesCount;
            BoardTile tileReturned = null;
            if (forScan != EmptyPositions)
                foreach (BoardTile tile in forScan)
                {
                    if (tile.Value == Board.EmptyTile)
                    {
                        possibleValuesCount = tile.PossibleValues.Count;
                        if (possibleValuesCount < minPossibleValues)
                        {
                            minPossibleValues = possibleValuesCount;
                            tileReturned = tile;
                        }
                    }
                }
            else
                foreach (BoardTile tile in forScan)
                {
                    possibleValuesCount = tile.PossibleValues.Count;
                    if (possibleValuesCount < minPossibleValues)
                    {
                        minPossibleValues = possibleValuesCount;
                        tileReturned = tile;
                    }
                }
            return tileReturned;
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