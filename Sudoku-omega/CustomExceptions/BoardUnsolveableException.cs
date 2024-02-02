using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.CustomExceptions
{
    internal class BoardUnsolvableException : Exception
    {
        public BoardUnsolvableException(string message) : base(message) { }
    }
}
