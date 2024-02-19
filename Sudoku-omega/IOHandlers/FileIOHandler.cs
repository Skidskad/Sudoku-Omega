using Sudoku_omega.CustomExceptions;
using Sudoku_omega.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.IOHandlers
{
    /// <summary>
    /// class representing IO handler that can write output and recieve input from and to a file  
    /// </summary>
    public class FileIOHandler : IOHandler
    {

        private StreamReader reader;
        private StreamWriter writer;

        public FileIOHandler(string inputFilePath, string outputFilePath)
        {
            this.reader = new StreamReader(inputFilePath);
            this.writer = new StreamWriter(outputFilePath);
            writer.NewLine = "\n";
        }
        /// <summary>
        /// method interacts with the Input file formated by the user according to the given
        /// instructions by former UI .
        /// method will try to read Input for a Sudoku board from the input file
        /// and throw an exception if it is not formated correctly.
        /// </summary>
        /// <param name="minValue">reference for a char that will hold the
        /// minimun value for a board given by the user after exiting this method </param>
        /// <param name="puzzleString"> reference for a string that will hold a representation
        /// board given by the user after exiting this method</param>
        public void Interact(ref char minValue, ref string puzzleString)
        {
                minValue = ReadChar();
                if (ReadLine() != "")
                    throw new WrongInputFileFormatException();
                puzzleString = ReadLine();
        }

        /// <summary>
        /// method interacts with the Input file formated by the user
        /// according to the given instructions by former UI .
        /// method will try to read a character from the input file that should
        /// indicate if the solving loop should be continued or not.
        /// method will throw an exception if the input file is formated incorrectly.
        /// </summary>
        /// <param name="keepSolving"> reference for a boolean variable from the cli
        /// that is changed by this method to indicate if the solving loop should 
        /// continue or not </param>
        public void ToNextInteraction(ref bool keepSolving)
        {
           char response = ReadChar();
            if (response is not 'Y' and not 'y')
            {
                WriteLine("Goodbye!");
                keepSolving = false;
            }
            else
            ReadLine();// next board input
        }
        public char ReadChar()
        {
            int ch = reader.Read(); 
            if (ch == -1)
            {
                throw new WrongInputFileFormatException();
            }
            return (char)ch;
        }

        public string ReadLine()
        {
            string line = reader.ReadLine(); 
            if (line == null)
            {
                throw new WrongInputFileFormatException();
            }
            return line;
        }

        public void WriteChar(char data)
        {
            writer.Write(data); 
            writer.Flush(); 
        }

        public void WriteLine(params object[] data)
        {
            foreach (var item in data)
            {
                writer.WriteLine(item);
            }
            writer.Flush();
        }

        public void Close()
        {
            if (reader != null)
            {
                reader.Close();
            }
            if (writer != null)
            {
                writer.Close();
            }
        }
    }
}
