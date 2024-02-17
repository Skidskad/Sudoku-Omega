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
    internal interface IOHandler
    {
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
