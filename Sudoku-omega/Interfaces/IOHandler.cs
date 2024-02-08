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
        char ReadChar();
        string ReadLine();
        void WriteChar(char data);
        void WriteLine(params object[] data);
    }
}
