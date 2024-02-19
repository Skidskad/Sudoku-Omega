using Sudoku_omega.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega
{
    /// <summary>
    /// class representing an IO handler that can write output and recieve input from and to the cli. 
    /// </summary>
    public class CLIIOHandler : IOHandler
    {

        /// <summary>
        /// method interacts with the user through the cli guiding him 
        /// on how and what to insert as input for a sudoku board
        /// </summary>
        /// <param name="minValue">reference for a char that will hold the
        /// minimun value for a board given by the user after exiting this method </param>
        /// <param name="puzzleString"> reference for a string that will hold a representation
        /// board given by the user after exiting this method</param>
        public void Interact(ref char minValue, ref string puzzleString)
        {
            WriteLine("Enter the minimum value (char) for the Sudoku puzzle:");
            minValue = ReadChar();
            WriteLine("");
            WriteLine($"Enter the Sudoku puzzle as a string " +
                $"(use {(char)((int)minValue - 1)} for empty cells) :");
            puzzleString = ReadLine();
        }

        /// <summary>
        /// method interacts with the user through the cli 
        /// and guides him on how to go on to solving another board
        /// and continuing the board loop or how to exit the program.
        /// </summary>
        /// <param name="keepSolving"> reference for a boolean variable from the cli
        /// that is changed by this method to indicate if the solving loop should 
        /// continue or not </param>
        public void ToNextInteraction(ref bool keepSolving)
        {
            char response;
            WriteLine("Do you want to solve another Sudoku puzzle? press Y , press any other key to exit");
            response = ReadChar();
            WriteLine("");
            if (response is not 'Y' and not 'y')
            {
                WriteLine("Goodbye!");
                keepSolving = false;
            }
        }
        public char ReadChar()
        {
            return Console.ReadKey().KeyChar; 
        }

        public string ReadLine()
        {
            return Console.ReadLine(); 
        }

        public void WriteChar(char data)
        {
            Console.Write(data); 
        }

        public void WriteLine(params object[] data)
        {
            foreach (var item in data)
            {
                Console.WriteLine(item);
            }
        }
    }
}
