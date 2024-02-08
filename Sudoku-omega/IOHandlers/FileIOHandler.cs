using Sudoku_omega.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku_omega.IOHandlers
{
    /// <summary>
    /// class representing an IO handler that can write output and recieve input from and to a file  
    /// </summary>
    internal class FileIOHandler : IOHandler
    {

        private StreamReader reader;
        private StreamWriter writer;
        private string inputFilePath;
        private string outputFilePath;

        public FileIOHandler(string inputFilePath, string outputFilePath)
        {
            this.inputFilePath = inputFilePath;
            this.outputFilePath = outputFilePath;
            this.reader = new StreamReader(inputFilePath);
            this.writer = new StreamWriter(outputFilePath, true); 
        }

        public char ReadChar()
        {
            int ch = reader.Read(); 
            if (ch == -1)
            {
                throw new EndOfStreamException("End of file reached");
            }
            return (char)ch;
        }

        public string ReadLine()
        {
            string line = reader.ReadLine(); 
            if (line == null)
            {
                throw new EndOfStreamException("End of file reached");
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
                writer.WriteLine(data);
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
