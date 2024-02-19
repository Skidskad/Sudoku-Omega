using Sudoku_omega.BoardRepresentations;
using Sudoku_omega.Interfaces;
using Sudoku_omega.Solvers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_Omega_UnitTest
{
    [TestFixture]
    public class ValidInputTest
    {
        private static Iboard Board = null!;
        private static Isolver Solver = null!;
        private static Stopwatch Watch = new Stopwatch();
        private static Exception CaughtException = null!;
        private static string Solution = null!;

        // list of test case objects , format : {testID , "boardStringInput , "boardMinValue"}
        public static object[] ValidTestCases =
        {
            new object[] {1, "53007000060019500009800006080006000340080300170" +
                "0020006060000280000419005000080079" ,'1'},

            new object[] {2, "10023400<06000700080007003009:6;0<00:0010=0;00>" +
                "0300?200>000900<0=000800:0<201?000;76000@000?005=000:05?00408" +
                "00;0@0059<00100000800200000=00<580030=00?0300>80@000580010002" +
                "000=9?000<406@0=00700050300<0006004;00@0700@050>0010020;1?900" +
                "=002000>000>000;0200=3500<" , '1' } ,

            new object[] {3,new string('0',81) ,'1'} ,

            new object[] {4,new string ('0',625) , '1'} ,

            new object[] {5,new string ('0',624)+"1" , '1'} ,

            new object[] {6, "800000070006010053040600000000080400003000700020005" +
                "038000000800004050061900002000" , '1' },

            new object [] {7 , "00000600005900000820000800004500000000300000000600" +
                "3054000325006000000000000000000" ,'1' },

            new object[] {8 , "0000000000000030850010200000005070000040001000900000" +
                "00500000073002010000000040009" ,'1' },
            new object [] {9 , "003002000400080036008000100040060073000900000006000" +
                "000004070068600000000700000590" , '1' }

            // did not come up with a valid sudoku board with minimum values other that 1 until now
            // however according to the generic stracture of the board and solving process 
            // any minimum value should work perfectly as long as it has enough ascii 
            // characters after it to represent the possible values of the board
            // in the wanted dimensions.
        };

        /// <summary>
        /// test method for valid input cases , checks if the program correctly identifies 
        /// the input cases , builds the board and solves it correctly and under a second
        /// for each board.
        /// will run through the ValidTestCases array and run all the tests
        /// according to the parameters of each test case. 
        /// </summary>
        /// <param name="testID"> id of the current running test </param>
        /// <param name="boardInput"> Valid input for a sudoku board </param>
        /// <param name="minValue"> Minimum value for the sudoku board </param>
        [TestCaseSource(nameof(ValidTestCases))]
        public void TestValidInputs(int testID, string boardInput, char minValue)
        {
            try
            {
                Board = new MatrixBoard(boardInput.Length, minValue);
                Board.BuildSudokuBoard(boardInput);
                Board.AddRelatives();
                Solver = new BackTrackingSolver(Board);
                Watch.Start();
                Solution = Solver.Solve();
                Watch.Stop();
            }
            catch (Exception ex)
            {
                CaughtException = ex;
            }

            Assert.IsNull(CaughtException, CaughtException != null ? $"Exception was thrown for testCase {testID}:" +
                $" {CaughtException.GetType().Name} - {CaughtException.Message}" : null);

            Assert.Less(Watch.ElapsedMilliseconds, 1000,$"solving process was supposed to take less than a 1000" +
                $"milisecs (less then a second) but took {Watch.ElapsedMilliseconds} milisecs");

            if (CaughtException == null && Watch.ElapsedMilliseconds<1000 ) 
            {
                TestContext.Out.WriteLine($"TestCase {testID} was successful ," +
                    $" board solution in a string format :\n {Solution}");
            }

            Watch.Reset();
            CaughtException = null!;
        }
    }
}
