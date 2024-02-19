using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.Interfaces
{
    /// <summary>
    /// interface for an input and output handler
    /// </summary>
    public interface IOHandler
    {
        /// <summary>
        /// method responsible for the Interaction with the user in this project
        /// </summary>
        /// <param name="minValue">reference for a char that will hold the
        /// minimun value for a board given by the user after exiting this method </param>
        /// <param name="puzzleString"> reference for a string that will hold a representation
        /// board given by the user after exiting this method</param>
        void Interact(ref char minValue , ref string puzzleString);

        /// <summary>
        /// method responsible to handle the transition to a new interaction with the user
        /// used in the solving loop part of the UI in this project ,
        /// the method will recieve input from the users chosen source of input
        /// which will indicate if the solving loop should continue or not .
        /// </summary>
        /// <param name="keepSolving"> reference to a boolean variable indicating 
        /// if the solving UI loop should continue to another interaction </param>
        void ToNextInteraction(ref bool keepSolving);

        /// <summary>
        /// method for reading a single character
        /// </summary>
        /// <returns> the readen character </returns>
        char ReadChar();

        /// <summary>
        /// method for reading a single line
        /// </summary>
        /// <returns> the readen line as a string </returns>
        string ReadLine();
        /// <summary>
        /// method for writing a single character 
        /// </summary>
        /// <param name="data"> character to be written </param>
        void WriteChar(char data);

        /// <summary>
        /// method for writing a single line 
        /// </summary>
        /// <param name="data"> the line to be written as a string </param>
        void WriteLine(params object[] data);
    }
}
