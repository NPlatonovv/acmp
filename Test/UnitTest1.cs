using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using acmp;

namespace GameOfLifeTestsProject
{
    [TestClass]
    public class GameOfLifeTests
    {
        private static void AssertGridEqual(char[][] expected, char[][] actual)
        {
            Assert.AreEqual(expected.Length, actual.Length, "Rows count differs");

            for (int i = 0; i < expected.Length; i++)
            {
                string exp = new string(expected[i]);
                string act = new string(actual[i]);
                Assert.AreEqual(exp, act, $"Row {i} differs. Expected: {exp}, Actual: {act}");
            }
        }

        GameOfLife game = new GameOfLife();

        [TestMethod]
        public void Sample1_5x5_k1()
        {
            int n = 5, m = 5;
            char[][] grid =
            {
                new[] {'*','*','.','.','.'},
                new[] {'.','.','*','*','.'},
                new[] {'.','*','.','.','.'},
                new[] {'.','.','*','.','.'},
                new[] {'.','.','.','*','.'}
            };

            int k = 1;
            char[][] result = grid;
            for (int gen = 0; gen < k; gen++)
                result = game.CalculateNextGeneration(result, n, m);

            char[][] expected =
            {
                new[] {'.','*','.','*','*'},
                new[] {'*','.','*','.','.'},
                new[] {'.','*','.','*','.'},
                new[] {'.','.','*','.','.'},
                new[] {'.','*','*','.','.'}
            };

            AssertGridEqual(expected, result);
        }

        [TestMethod]
        public void Sample2_5x5_k5()
        {
            int n = 5, m = 5;
            char[][] grid =
            {
                new[] {'*','*','.','.','.'},
                new[] {'.','.','*','*','.'},
                new[] {'.','*','.','.','.'},
                new[] {'.','.','*','.','.'},
                new[] {'.','.','.','*','.'}
            };

            int k = 5;
            char[][] result = grid;
            for (int gen = 0; gen < k; gen++)
                result = game.CalculateNextGeneration(result, n, m);

            char[][] expected =
            {
                new[] {'.','*','*','*','.'},
                new[] {'.','*','.','.','.'},
                new[] {'.','*','.','.','.'},
                new[] {'.','.','*','*','.'},
                new[] {'.','.','.','.','.'}
            };

            AssertGridEqual(expected, result);
        }

        [TestMethod]
        public void Sample3_4x7_k5()
        {
            int n = 4, m = 7;
            char[][] grid =
            {
                new[] {'.','*','.','*','.','*','.'},
                new[] {'*','.','*','.','*','.','*'},
                new[] {'.','*','.','*','.','*','.'},
                new[] {'*','.','*','.','*','.','*'}
            };

            int k = 5;
            char[][] result = grid;
            for (int gen = 0; gen < k; gen++)
                result = game.CalculateNextGeneration(result, n, m);

            char[][] expected =
            {
                new[] {'.','.','.','.','.','.','.'},
                new[] {'.','.','.','.','.','.','.'},
                new[] {'.','.','.','.','.','.','.'},
                new[] {'.','.','.','.','.','.','.'}
            };

            AssertGridEqual(expected, result);
        }
    }
}
