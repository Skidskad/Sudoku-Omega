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
            while (keepSolving)
            {
                Console.WriteLine("Enter the minimum value (char) for the Sudoku puzzle:");
                char minValue = Console.ReadKey().KeyChar;
                Console.WriteLine(); 
                Console.WriteLine("Enter the Sudoku puzzle as a string (use '0' for empty cells):");
                string puzzleString = Console.ReadLine();
                try
                {
                    Stopwatch watch = new Stopwatch();
                    watch.Start();
                    Iboard board = new MatrixBoard(puzzleString, minValue);
                    board.buildSudokuBoard(puzzleString);
                    Isolver solver = new BackTrackingSolver(board);
                    solver.solve();
                    watch.Stop();
                    Console.WriteLine(watch.ElapsedMilliseconds);
                    Console.WriteLine("Sudoku solved successfully.");
                }
                catch (BoardUnsolvableException e)
                {
                    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
                }
                catch (WrongBoardInputException e)
                {
                    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
                }

                Console.WriteLine("Do you want to solve another Sudoku puzzle? press Y , press any other key to exit");
                char response = Console.ReadKey().KeyChar;
                Console.WriteLine(); 

                if (response != 'Y' && response != 'y')
                {
                    Console.WriteLine("Goodbye!");
                    keepSolving = false; 
                }
            }
        }
    }
}
