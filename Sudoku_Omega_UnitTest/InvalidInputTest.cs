using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sudoku_omega.CustomExceptions;
using Sudoku_omega.Interfaces;
using Sudoku_omega.BoardRepresentations;
using Sudoku_omega.Solvers;
using Sudoku_omega.IOHandlers;
using System.Linq.Expressions;

namespace Sudoku_Omega_UnitTest
{
    [TestFixture]
    public class InvalidInputTest
    {
       private static Iboard Board = null!;
       private static Isolver Solver = null!;
       private static Exception CaughtException = null!;

        // list of test case objects , format : {testID , "boardStringInput , "boardMinValue" ,
        // type of the expected exception from trying to build and solve a board based on these arguments}
        public static object[] InvalidTestCases = {
            new object[] {1,"00",'1', typeof(WrongBoardInputException)} ,

            new object[] {2,"5300700006001950000~80000608000:0003400803001:00020006060000280000419005000080079"
            ,'1',typeof(WrongBoardInputException)},

            new object[] {3,"53007000060019500009800006080006000340080300170" +
                "00200060600002800004190050000800790000000000000000000", '1' , typeof(WrongBoardInputException)} ,

            new object[]{4,new string('0', 1296 /* 36x36 board */) , '1' ,  typeof(WrongBoardInputException)},

            new object[]{5,"5300700006001950000~80000608000:0003400803001:00020006060000280000419005000080079"
            ,':',typeof(WrongBoardInputException)},

            new object[]{6,new string('0', 81) , '~' , typeof(WrongBoardInputException)} ,

            new object[]{7,new string('0', 79)+"55" , '1' , typeof(BoardUnsolvableException)},

            new object[]{8, "100000000000100000000000005000000100000000000000000000000000000000000010000000000", 
            '1' ,  typeof(BoardUnsolvableException)} ,
            new object[]{9,"", '1',typeof(WrongBoardInputException)},
            new object[]{10, "<3685;:@7?12=49>?51:<93=>64;@2872;@=7>845:93<6?1>9746?21<8@=;:5318?39<570000>=4@4" +
                "6:2;=?00000917<=@;>32400000856:7<951@6>8=:4?3;23?2@48<56;7:1>=987=9:3;61>2<5?@45:46?1>9@3=87<2" +
                ";;><1@7=2495?:836:23?851<;@6749>=948;>:73=2<56@1?@15<=69;?43>27:86=>724@?:1893;<5",'1',typeof(BoardUnsolvableException)}
        };

        /// <summary>
        /// test method for invalid input cases , checks if the program correctly identifies 
        /// invalid input cases.
        /// will run through the InvalidTestCases array and run all the tests
        /// according to the parameters of each test case.
        /// </summary>
        /// <param name="testID"> id of the current running test </param>
        /// <param name="boardInput"> invalid input for a sudoku board </param>
        /// <param name="minValue"> minimum value for the sudoku board </param>
        /// <param name="expectedException"> the exception expected to be thrown as a result
        /// of trying to build and solve a sudoku board based on the parameters in the test case object</param>
        [TestCaseSource(nameof(InvalidTestCases))]
        public void TestInvalidInputs (int testID,string boardInput , char minValue , Type expectedException )
        {
            try
            {
                Board = new MatrixBoard(boardInput.Length, minValue);
                Board.BuildSudokuBoard(boardInput);
                Board.AddRelatives();
                Solver = new BackTrackingSolver(Board);
                Solver.Solve();
            }
            catch (Exception ex)
            {
                CaughtException = ex;
            }
            Assert.IsNotNull(CaughtException,CaughtException is null ?
                $"No exception was thrown for testCase {testID}":null);

            Assert.IsInstanceOf(expectedException, CaughtException, $"testCase {testID} " +
                $"threw an unexpected exception type.\n Expected: {expectedException.Name}" +
                $", Actual: {CaughtException.GetType().Name}");

            // Log success message to the test log
            if (CaughtException != null && CaughtException.GetType() == expectedException)
            {
                TestContext.Out.WriteLine($"TestCase {testID} successfully threw the correct exception" +
                    $": {CaughtException.GetType().Name} - {CaughtException.Message}");
            }

            CaughtException = null!;
        }
    }
}

