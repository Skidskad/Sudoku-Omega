using Sudoku_omega.CustomExceptions;
using Sudoku_omega.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.Solvers
{
    /// <summary>
    /// solver class that implements the Isolver interface
    /// this class focuses on solving a sudoku using an optimized
    /// ruled base version of the backtracking recursive algorythm
    /// </summary>
    public class BackTrackingSolver : Isolver
    {

        public Iboard Board { get; set; }
        public List<BoardTile> EmptyPositions { get; set; }
        private bool IterateFriends { get; set; } 

        /// <summary>
        /// Constructor for a BackTrackingSolver
        /// the constructor will recieve a built sudoku board (Iboard interface)
        /// the constructor will update the possible values for each tile on the board
        /// based on the existing tiles and create a list of tiles that are empty (with no value )
        /// </summary>
        /// <param name="board"> the board that will be the base for the construction of the solver</param>
        public BackTrackingSolver(Iboard board)
        {
            this.Board = board;
            EmptyPositions = new List<BoardTile>();
            BoardTile tile;
            HashSet<char> uniqueValues = new HashSet<char>();
            for (int i = 0; i < board.Dimension; i++)
                for (int j = 0; j < board.Dimension; j++)
                {
                    tile = Board.GetTile(i, j);
                    if (tile.Value != board.EmptyTile)
                    {
                        uniqueValues.Add(tile.Value);
                        RemovePossibleValues(tile);
                    }
                    else
                        EmptyPositions.Add(tile);
                }
            IterateFriends = uniqueValues.Count < Board.Dimension-1;
        }

        /// <summary>
        /// method recieves a tile after a new value was given to it
        /// the method will update all of the possible values of the tiles in
        /// the same row , col , block ( remove the updated num as a possibility from those tiles)
        /// </summary>
        /// <param name="tileUpdated"> tile which value was recently changed</param>
        /// <returns> list of tiles that had the updated value as a possibility and were updated by 
        /// the method (possibility was removed)</returns>
    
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

        /// <summary>
        /// method recieves a collection of tiles using the IEnumerable interface 
        /// that were recently updated by RemovePossibleValues()
        /// (a certain number was removed from them as a possibilty)
        /// the method iterates through the collection and
        /// retrieves the removed number to the possible values list of each tile in the list
        /// </summary>
        /// <param name="posRemoved"> collection of tiles where a possibility was removed</param>
        /// <param name="updatedValue"> the possibility that was removed</param>
        private void RetrieveRemovedPossibilitys(IEnumerable<BoardTile> posRemoved, char updatedValue)
        {
            foreach (BoardTile tile in posRemoved)
            {
                tile.PossibleValues.Add(updatedValue);
            }
        }

        /// <summary>
        /// method for solving the sudoku board on which the solver was built uppon
        /// it will try to call the backtracking solving algorythm and check if the solving process 
        /// was succesful
        /// </summary>
        /// <returns> a string representing the solved board if the solving process succeded
        /// (if the board is solveable) , if not , throws an exception </returns>
        /// <exception cref="BoardUnsolvableException"> exception representing a state where
        /// the solver was built based on an unsolveable board </exception>
        public string Solve()
        {
            BoardTile dummy = new BoardTile('0', Board);
            if (SolveSudokuReq(FindLeastPossibleValues(dummy
                /* "garbage" tile with no related tiles so the FindLeastPossibleValues
                 * method will start from the tile with the least possible values overall on the board */)))
            {
                return ConvertMatrixToString();
            }
            else
                throw new BoardUnsolvableException();
        }
        /// <summary>
        /// the main solving method of this solver class
        /// a recursive backtracking solving algorythm that will try to
        /// "guess" a possibly value of a tile each time and try to move forward in the solving process
        /// each time a tile with no possiblt values is encountered the method returns false and backtracks
        /// </summary>
        /// <param name="tile"> the tile for which the current iteration of the solving process
        /// will try to guess its correct value </param>
        /// <returns> true if the board is solved (no more empty tiles in the board)
        /// , false if the solving process failed (supposed to happen only for unsolveable boards)</returns>
        private bool SolveSudokuReq(BoardTile tile)
        {
            if (tile == null)
                return true;
            EmptyPositions.Remove(tile);
            foreach (char value in tile.PossibleValues)
            {
                tile.Value = value;
                List<BoardTile> posRemoved = RemovePossibleValues(tile);
                if (SolveSudokuReq(FindLeastPossibleValues(tile)))
                    return true;
                RetrieveRemovedPossibilitys(posRemoved, value);
                tile.Value = Board.EmptyTile;
            }
            EmptyPositions.Add(tile);
            return false;
        }

        /// <summary>
        /// methods iterates through a tile's related tiles and searches for the one
        /// with the least possible values to continue the solving process on ,
        /// if no one of the tiles relatives is empty the method will search for 
        /// the empty tile with the least possible values throughout the entire board
        /// </summary>
        /// <param name="tile"> the tile which value was recently guessed by the solving process
        /// , the method will iterate through this tile's related tiles </param>
        /// <returns> the next tile for iteration in the solving process or null if the board is solved 
        /// (no empty tiles were left) </returns>
        public BoardTile FindLeastPossibleValues(BoardTile tile)
        {
            int minPossibleValues = int.MaxValue;
            int possibleValuesCount;
            BoardTile tileReturned = null!;
            if(IterateFriends)
            foreach (BoardTile related in tile.RelatedTiles)
            {
                if (related.Value == Board.EmptyTile)
                {
                    possibleValuesCount = related.PossibleValues.Count;
                    if (possibleValuesCount < minPossibleValues)
                    {
                        minPossibleValues = possibleValuesCount;
                        tileReturned = related;
                    }
                }
            }
            if (tileReturned == null)
                {
                   foreach (BoardTile emptyTile in EmptyPositions)
                   {
                       possibleValuesCount = emptyTile.PossibleValues.Count;
                       if (possibleValuesCount < minPossibleValues)
                       {
                          minPossibleValues = possibleValuesCount;
                          tileReturned = emptyTile;
                       }
                   }
                }
            return tileReturned!;
        }

        /// <summary>
        /// method will be called after a board is successfully solved
        /// the method will return a representation of the solved board as a one
        /// line string 
        /// </summary>
        /// <returns></returns>
        private string ConvertMatrixToString()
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