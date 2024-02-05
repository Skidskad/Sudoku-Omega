using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.Interfaces
{
    internal interface IOHandler
    {
        char ReadChar();
        string ReadString();
        void WriteChar(char data);

        void WriteLine(string data);
    }
}
