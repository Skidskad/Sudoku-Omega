using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.CustomExceptions
{
    internal class WrongBoardException :Exception
    {
        public WrongBoardException(string message) : base(message) { }
    }
}
