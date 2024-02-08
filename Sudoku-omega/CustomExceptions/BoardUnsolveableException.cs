using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.CustomExceptions
{
    internal class BoardUnsolvableException : Exception
    {
        /// <summary>
        /// exception indicating the input represents an unsolveable sudoku board
        /// </summary>
        public BoardUnsolvableException() : base("board is unsolvable") { }
    }
}
