using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.CustomExceptions
{
    internal class WrongBoardInputException : Exception
    {
        public WrongBoardInputException(string message) : base(message) { }
    }
}
