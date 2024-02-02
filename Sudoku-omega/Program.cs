using Sudoku_omega.CustomExceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter the minimum value (char) for the Sudoku puzzle:");
                char minValue = Console.ReadKey().KeyChar;
                Console.WriteLine(); // Move to the next line

                Console.WriteLine("Enter the Sudoku puzzle as a string (use '0' for empty cells):");
                string puzzleString = Console.ReadLine();
                try
                {
                    Solver solver = new Solver(puzzleString, minValue);
                    solver.solve(puzzleString, minValue);
                    Console.WriteLine("Sudoku solved successfully:");
                }
                catch (BoardUnsolvableException e)
                {
                    Console.WriteLine($"Error: {e.Message}");
                }
                catch (WrongBoardInputException e)
                {
                    Console.WriteLine($"Error: {e.Message}");
                }

                Console.WriteLine("Do you want to solve another Sudoku puzzle? press Y , press any other key to exit");
                char response = Console.ReadKey().KeyChar;
                Console.WriteLine(); // Move to the next line

                if (response != 'Y' && response != 'y')
                {
                    Console.WriteLine("Goodbye!");
                    break; // Exit the loop if the user doesn't want to continue
                }
            }
        }
    }
}
