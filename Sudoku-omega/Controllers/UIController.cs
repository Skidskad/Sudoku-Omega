using Sudoku_omega.BoardRepresentations;
using Sudoku_omega.Interfaces;
using Sudoku_omega.Solvers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.Controllers
{
    /// <summary>
    /// controller calss for the UI class in this project.
    /// the classes purpose is to connect between the UI layer and the 
    /// logical \ algorythmic layer of the project
    /// </summary>
    public class UIController
    {
        /// <summary>
        /// method recieves input from the user via the UI class
        /// and then tries to create a board and solve it according to the given input
        /// </summary>
        /// <param name="minValue"> minimum value for a sudoku board</param>
        /// <param name="puzzleString"> a one line string representing the sudoku puzzle for solving </param>
        /// <returns></returns>
        public static (string,string) InitiateSolvingProcess(char minValue , string puzzleString)
        {
            string solutionOneLiner, solutionBoardFormat;
            if (puzzleString == null)
                throw new EndOfStreamException("EOF encountered in input.");
            // can change construction here for future different board representation
            Iboard board = new MatrixBoard(puzzleString.Length, minValue);
            board.BuildSudokuBoard(puzzleString);
            board.AddRelatives();
            // can change construction here for future different solving method 
            Isolver solver = new BackTrackingSolver(board);
            solutionOneLiner = solver.Solve();
            solutionBoardFormat = board.ToString();
            return (solutionOneLiner, solutionBoardFormat);
        }
    }
}
