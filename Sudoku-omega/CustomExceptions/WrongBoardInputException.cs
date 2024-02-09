using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.CustomExceptions
{
    internal class WrongBoardInputException : Exception
    {
        /// <summary>
        /// exception indicating the input for creating a board was invalid
        /// </summary>
        /// <param name="message"> informative message on why the input is wrong </param>
        public WrongBoardInputException(string message) : base(message) { }
    }
}
