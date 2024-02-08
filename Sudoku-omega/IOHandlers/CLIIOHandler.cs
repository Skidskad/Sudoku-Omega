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
        /// <summary>
        /// class representing an IO handler that can write output and recieve input from and to the cli. 
        /// </summary>
        public char ReadChar()
        {
            Console.Write("Enter a character: ");
            return Console.ReadKey().KeyChar; 
        }

        public string ReadLine()
        {
            return Console.ReadLine(); 
        }

        public void WriteChar(char data)
        {
            Console.Write(data); 
        }

        public void WriteLine(params object[] data)
        {
            foreach (var item in data)
            {
                Console.WriteLine(item);
            }
        }
    }
}
