using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega
{
    internal interface IBoard
    {
        public static char EmptyTile;
        public static char MinValue ;
        public abstract int Dimension { get; }
        public abstract int SubSquareDimension { get; }

        public abstract void ValidateAndInitialize(string input);
    }
}
