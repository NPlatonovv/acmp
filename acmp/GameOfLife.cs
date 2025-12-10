using System;
using System.IO;

namespace acmp
{
    public class GameOfLife
    {
        public  char[][] CalculateNextGeneration(char[][] grid, int n, int m)
        {
            char[][] next = new char[n][];
            for (int i = 0; i < n; i++)
                next[i] = new char[m];

            for (int x = 0; x < n; x++)
            {
                for (int y = 0; y < m; y++)
                {
                    int alive = CountAliveNeighbors(grid, x, y, n, m);
                    bool isAlive = grid[x][y] == '*';

                    if (isAlive)
                    {
                        next[x][y] = (alive == 2 || alive == 3) ? '*' : '.';
                    }
                    else
                    {
                        next[x][y] = (alive == 3) ? '*' : '.';
                    }
                }
            }

            return next;
        }

        private int CountAliveNeighbors(char[][] grid, int x, int y, int n, int m)
        {
            int count = 0;

            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0)
                        continue;

                    // Склейка страниц
                    int nx = (x + dx + n) % n; 
                    int ny = (y + dy + m) % m;

                    if (grid[nx][ny] == '*')
                        count++;
                }
            }

            return count;
        }
    }
}
