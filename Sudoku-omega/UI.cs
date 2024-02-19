using Sudoku_omega.Interfaces;
using Sudoku_omega.IOHandlers;
using Sudoku_omega.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sudoku_omega.CustomExceptions;
using System.Diagnostics;

namespace Sudoku_omega
{
    /// <summary>
    /// class for handeling the user - interaction process in this project
    /// </summary>
    public class UI
    {
        /// <summary>
        /// method for initiating the UI process
        /// </summary>
        public static void InitiateUI()
        {
            IOHandler handler = StartMenuUI();
            if (handler != null)
                InputMenuUI(handler);
        }
        /// <summary>
        /// method responsible for handeling the first stage of the UI 
        /// which is the user choosing his source of input for sudoku boards
        /// the user can choose a source or choose to exit the program.
        /// </summary>
        /// <returns>
        /// the method will return the appropriate IOhandler object or return null 
        /// if the user chooses to exit
        /// </returns>
        private static IOHandler StartMenuUI()
        {
            char response;
            IOHandler handler;
            string projectRoot = Directory.GetParent(Environment.CurrentDirectory)?.Parent?.Parent?.FullName!;

            Console.WriteLine("choose between the two options 1/2 , press any other character to exit :\n" +
                "'1' : recieve the input for the board from a file (Input.txt) , " +
                "also get the results in a file (OutPut.txt)\n" +
                "'2' : recieve the input for the board from here (from cli) , recieve result here as well\n" +
                "enter your choise :");
            response = Console.ReadKey().KeyChar;
            Console.WriteLine();
            if (response == '1')
            {
                Console.WriteLine("make sure Input.txt file is stractured like this before continuing :\n\n" +
                    "*first line* : a single char representing the minumum value the board will contain\n\n" +
                    "*second line* : the entire input for the board as a one line string. \n" +
                    "you must use the character 1 step before the minValue " +
                    "in the ascii table to represent empty tiles \n\n" +
                    "*third line* : a single char ," +
                    " 'y' for continuing to another board \n(repreat same format from before starting at the next line)" +
                    "\n, any other character for stopping the solving process (after the final board Input) \n\n" +
                    "Continue ('c') , go back to menu ('b') ? , press any other character to exit");
                response = Console.ReadKey().KeyChar;
                Console.WriteLine();
                if (response == 'c')
                {
                    handler = new FileIOHandler(Path.Combine(projectRoot, @"Files\InPut.txt")
                        , Path.Combine(projectRoot, @"Files\OutPut.txt"));
                    return handler;
                }
                else if (response == 'b')
                {
                    return StartMenuUI();
                }
                else
                    return null!;
            }
            else if (response == '2')
            {
                handler = new CLIIOHandler();
                return handler;
            }
            else
                return null!;
        }

        /// <summary>
        /// method responsible the second stage of the UI (method is always called after StartMenuUI()) 
        /// which is the solving loop.
        /// the handler will recieve input from the user by the selected source.
        /// the handler will call the controller to initiate the building and solving process 
        /// of a given input.
        /// the method will catch and display exceptions and their messages if they happen during the 
        /// UI or build-solve process, or if all goes well ,it will display the results in the 
        /// appropriate OutPut destination.
        /// the solving loop will continue to run until the exiting conditions are met
        /// </summary>
        /// <param name="handler"> IOHandler appropriate to the user's choise to handle IO </param>
        private static void InputMenuUI(IOHandler handler)
        {
            int boardCnt = 1;
            bool keepSolving = true;
            char minValue='D';
            string puzzleString="",solutionOneLiner, solutionBoardFormat;
            Stopwatch watch = new Stopwatch();
            while (keepSolving)
            {
                  try
                  {
                      handler.Interact(ref minValue, ref puzzleString);
                      watch.Start();
                      (solutionOneLiner, solutionBoardFormat) = 
                      UIController.InitiateSolvingProcess(minValue, puzzleString);
                      watch.Stop();
                      handler.WriteLine("Sudoku " + boardCnt + " solved successfully.");
                      handler.WriteLine("Solving time :" + watch.ElapsedMilliseconds + "ms");
                      handler.WriteLine("Solution in string : " + solutionOneLiner);
                      handler.WriteLine("solution in board format : \n" + solutionBoardFormat + "\n");
                      watch.Reset();
                  }
                  catch (Exception e)
                  {
                      handler.WriteLine($"sudoku {boardCnt} : {e.GetType().Name}: {e.Message}");
                      return;
                  }
                  boardCnt++;
                  try
                  {
                      handler.ToNextInteraction(ref keepSolving);
                  }
                  catch (Exception e)
                  {
                     handler.WriteLine($"sudoku {boardCnt} : {e.GetType().Name}: {e.Message}");
                     return;
                  }
            }
        }
    }
}
