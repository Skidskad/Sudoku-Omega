using Sudoku_omega.CustomExceptions;
using Sudoku_omega.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sudoku_omega.BoardRepresentations;
using Sudoku_omega.Solvers;

namespace Sudoku_omega
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool keepSolving = true;
            IOHandler handler = new CLIIOHandler(); //can change construction here if a different input handler is needed
            char minValue;
            string puzzleString;
            string solution;
            while (keepSolving)
            {
                handler.WriteLine("Enter the minimum value (char) for the Sudoku puzzle:");
                minValue = handler.ReadChar();
                handler.WriteLine(""); 
                handler.WriteLine("Enter the Sudoku puzzle as a string (use '0' for empty cells):");
                puzzleString = handler.ReadLine();
                try
                {
                    if (puzzleString.Length == 0)
                        throw new WrongBoardInputException("no input");
                    Stopwatch watch = new Stopwatch();
                    watch.Start();
                    //can change construction here for a different board representation
                    Iboard board = new MatrixBoard(puzzleString.Length, minValue); 
                    board.BuildSudokuBoard(puzzleString);
                    watch.Stop();
                    handler.WriteLine("build :"+watch.ElapsedMilliseconds);
                    // can change construction here for different solving method 
                    Isolver solver = new BackTrackingSolver(board);
                    watch.Restart();
                    solution = solver.Solve();
                    watch.Stop();
                   handler.WriteLine(watch.ElapsedMilliseconds);
                    handler.WriteLine("Sudoku solved successfully.");
                }
                catch (BoardUnsolvableException e)
                {
                    handler.WriteLine($"{e.GetType().Name}: {e.Message}");
                }
                catch (WrongBoardInputException e)
                {
                    handler.WriteLine($"{e.GetType().Name}: {e.Message}");
                }

                handler.WriteLine("Do you want to solve another Sudoku puzzle? press Y , press any other key to exit");
                char response = handler.ReadChar();
                handler.WriteLine(""); 

                if (response != 'Y' && response != 'y')
                {
                    handler.WriteLine("Goodbye!");
                    keepSolving = false; 
                }
            }
        }
    }
}
