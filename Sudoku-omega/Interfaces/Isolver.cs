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
        /// * Board : the board on which the solver was built of 
        /// </summary>
        Iboard Board { get; set; }

        /// <summary>
        /// the main solving method of a solver object , will be called after a solver was built
        /// based on a certain board and try to solve it
        /// method will return the solved board as a one line string if the solving process was successful 
        /// , else it will throw an appropriate exception (BoardUnsolveableException)
        /// </summary>
        /// <returns></returns>
        string Solve();
    }
}
