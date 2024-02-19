using Sudoku_omega.CustomExceptions;
using Sudoku_omega.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sudoku_omega.BoardRepresentations;
using Sudoku_omega.Solvers;
using Sudoku_omega.IOHandlers;

namespace Sudoku_omega
{
    internal class Program
    {
        /// <summary>
        /// main program of this project , Interacts with the
        /// user to recieve input for sudoku boards and attempts to solve them.
        /// </summary>
        static void Main(string[] args)
        {
            UI.InitiateUI();
        }
    }
}