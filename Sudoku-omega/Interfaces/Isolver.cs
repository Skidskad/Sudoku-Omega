using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.Interfaces
{
    internal interface Isolver
    {
        Iboard board { get; set; }
        void solve();
    }
}
