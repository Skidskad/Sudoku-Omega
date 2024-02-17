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
        static void Main(string[] args)
        {
            bool keepSolving = true;
            bool startMenu = true;
            int boardCnt = 0;
            char minValue = '1';
            IOHandler handler = new CLIIOHandler();
            string puzzleString = "";
            string solution = "";
            char response = '1';
            string projectRoot = Directory.GetParent(Environment.CurrentDirectory)?.Parent?.Parent?.FullName!;
            while (startMenu)
            {
                Console.WriteLine("choose between the two options 1/2 , press any other character to exit :\n" +
                    "1 : recieve the input for the board from a file (Input.txt) , " +
                    "also get the result in a file (OutPut.txt)\n" +
                    "2: recieve the input for the board from here (from cli) , recieve result here also");
                response = Console.ReadKey().KeyChar;
                Console.WriteLine();
                if (response == '1')
                {
                    Console.WriteLine("make sure Input.txt file is stractured like this before continuing :\n" +
                        "first line : a single char representing the minumum value the board will contain\n" +
                        "second line : the entire input for the board as a one line string \n" +
                        "third line : a single char 'y' or 'n' , 'n' for exiting and" +
                        " 'y' for continuing (repreat same format from before starting at the next line)\n" +
                        "Continue ('c') , go back to menu ('b') ? , press any other character to exit");
                    response = Console.ReadKey().KeyChar;
                    Console.WriteLine();
                    if (response == 'c')
                    {
                        handler = new FileIOHandler(Path.Combine(projectRoot, @"Files\InPut.txt")
                            , Path.Combine(projectRoot, @"Files\OutPut.txt"));
                        startMenu = false;
                    }
                    else if (response != 'b')
                    {
                        startMenu = false;
                        keepSolving = false;
                    }
                }
                else if (response != '2')
                {
                    startMenu = false;
                    keepSolving = false;
                }
                startMenu = false;
            }
            while (keepSolving)
            {
                boardCnt++;
                if (handler is CLIIOHandler)
                {
                    handler.WriteLine("Enter the minimum value (char) for the Sudoku puzzle:");
                    minValue = handler.ReadChar();
                    handler.WriteLine("");
                    handler.WriteLine("Enter the Sudoku puzzle as a string :");
                    puzzleString = handler.ReadLine();
                }
                else
                {
                    try
                    {
                        minValue = handler.ReadChar();
                        if (handler.ReadLine() != "")
                            throw new WrongInputFileFormatException();
                        puzzleString = handler.ReadLine();
                    }
                    catch (EndOfStreamException)
                    {
                        handler.WriteLine("input file not formatted correctly.");
                        return;
                    }
                    catch (WrongInputFileFormatException e)
                    {
                        handler.WriteLine($"sudoku {boardCnt} : {e.GetType().Name}: {e.Message}");
                        return;
                    }
                }
                try
                {
                    if (puzzleString.Length == 0)
                        throw new WrongBoardInputException("no input");
                    Stopwatch watch = new Stopwatch();
                    // can change construction here for future different board representation
                    Iboard board = new MatrixBoard(puzzleString.Length, minValue);
                    board.BuildSudokuBoard(puzzleString);
                    board.AddRelatives();
                    // can change construction here for future different solving method 
                    Isolver solver = new BackTrackingSolver(board);
                    watch.Start();
                    solution = solver.Solve();
                    watch.Stop();
                    handler.WriteLine("Sudoku " + boardCnt + " solved successfully.");
                    handler.WriteLine("Solving time :" + watch.ElapsedMilliseconds + "ms");
                    handler.WriteLine("Solution in string : " + solution);
                    handler.WriteLine("solution in board format : \n" + board.ToString() + "\n");
                }
                catch (BoardUnsolvableException e)
                {
                    handler.WriteLine($"sudoku {boardCnt} : {e.GetType().Name}: {e.Message}");
                }
                catch (WrongBoardInputException e)
                {
                    handler.WriteLine($"sudoku {boardCnt} : {e.GetType().Name}: {e.Message}");
                }
                if (handler is CLIIOHandler)
                {
                    handler.WriteLine("Do you want to solve another Sudoku puzzle? press Y , press any other key to exit");
                    response = handler.ReadChar();
                    handler.WriteLine("");
                }
                else
                {
                    try
                    {
                        response = handler.ReadChar();
                    }
                    catch (EndOfStreamException)
                    {
                        handler.WriteLine($"in sudoku {boardCnt} input file not formatted correctly.");
                    }
                }
                if (response is not 'Y' and not 'y')
                {
                    handler.WriteLine("Goodbye!");
                    keepSolving = false;
                }
                else if (handler is FileIOHandler)
                {
                    try
                    {
                        handler.ReadLine();
                    }
                    catch (EndOfStreamException)
                    {
                        handler.WriteLine("input file not formatted correctly .");
                    }
                }
            }
        }
    }
}