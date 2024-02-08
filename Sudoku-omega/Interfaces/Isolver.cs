using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.Interfaces
{
    internal interface Isolver
    {
        /// <summary>
        /// interface for a class representing an object capable of solving a sudoku board
        /// can be implemented multiple times with different algorythms
        /// </summary>

        Iboard Board { get; set; }
        String Solve();
    }
}
