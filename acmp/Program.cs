using acmp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace acmp
{
    internal class Program
    {
        public static void Main()
        {
            GameOfLife game = new GameOfLife();
            StreamReader reader = null;
            StreamWriter writer = null;

            try
            {
                reader = new StreamReader("INPUT.TXT");
                writer = new StreamWriter("OUTPUT.TXT");

                string header = reader.ReadLine();
                if (header == null)
                    throw new InvalidOperationException("Empty INPUT.TXT");

                string[] parts = header.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                int n = int.Parse(parts[0]);  // кол-во строк
                int m = int.Parse(parts[1]);  // кол-во символов
                int k = int.Parse(parts[2]);  // кол-во поколений

                char[][] grid = new char[n][];
                for (int i = 0; i < n; i++)
                {
                    string line = reader.ReadLine();
                    if (line == null || line.Length != m)
                        throw new InvalidOperationException("Invalid grid line");
                    grid[i] = line.ToCharArray();
                }

                for (int gen = 0; gen < k; gen++)
                {
                    grid = game.CalculateNextGeneration(grid, n, m);
                }

                for (int i = 0; i < n; i++)
                {
                    writer.WriteLine(new string(grid[i]));
                }
            }
            finally
            {
                if (reader != null)
                    reader.Dispose();
                if (writer != null)
                    writer.Dispose();
            }
        }
    }
}
