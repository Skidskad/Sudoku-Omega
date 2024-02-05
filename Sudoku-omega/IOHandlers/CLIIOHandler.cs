using Sudoku_omega.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega
{
    internal class CLIIOHandler : IOHandler
    {

        public char ReadChar()
        {
            Console.Write("Enter a character: ");
            return Console.ReadKey().KeyChar; 
        }

        public string ReadString()
        {
            Console.Write("\nEnter a string: ");
            return Console.ReadLine(); 
        }

        public void WriteChar(char data)
        {
            Console.Write(data); 
        }

        public void WriteLine(String data)
        {
            Console.Write(data);
        }
    }
}
