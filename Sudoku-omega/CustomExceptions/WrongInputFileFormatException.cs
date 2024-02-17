using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.CustomExceptions
{
    internal class WrongInputFileFormatException:Exception
    {
        /// <summary>
        /// exception indicating the input.txt file which is supposed to contain the data
        /// for boards to be solved by the program is not formated correctly 
        /// </summary>
        public WrongInputFileFormatException() : base("Input file format is incorrect.") { }
    }
}
