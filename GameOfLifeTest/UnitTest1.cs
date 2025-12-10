using acmp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUnit.Framework;
using System;

[TestFixture]
public class GameOfLifeTests
{
    GameOfLife game = new GameOfLife();
    [Test]
    public void Sample1_5x5_k1()
    {
        int n = 5, m = 5;
        char[][] grid = new char[][]
        {
        new char[] {'*','*','.','.','.'},
        new char[] {'.','.','*','.','.'},
        new char[] {'.','*','.','.','.'},
        new char[] {'.','.','*','.','.'},
        new char[] {'.','.','*','.','.'}
        };

        int k = 1;
        char[][] result = grid;
        for (int gen = 0; gen < k; gen++)
            result = GameOfLife.CalculateNextGeneration(result, n, m);

        char[][] expected = new char[][]
        {
        new char[] {'.','*','.','.','*'},
        new char[] {'*','.','.','.','.'},
        new char[] {'.','*','.','*','.'},
        new char[] {'.','.','*','.','.'},
        new char[] {'.','*','.','.','.'}
        };

        Assert.That(expected, Is.EqualTo(result));
    }

    [Test]
    public void Sample2_5x5_k5()
    {
        int n = 5, m = 5;
        char[][] grid = new char[][]
        {
        new char[] {'*','*','.','.','.'},
        new char[] {'.','.','*','.','.'},
        new char[] {'.','*','.','.','.'},
        new char[] {'.','.','*','.','.'},
        new char[] {'.','.','*','.','.'}
        };

        int k = 5;
        char[][] result = grid;
        for (int gen = 0; gen < k; gen++)
            result = GameOfLife.CalculateNextGeneration(result, n, m);

        char[][] expected = new char[][]
        {
        new char[] {'.','*','*','*','.'},
        new char[] {'.','.','.','.','.'},
        new char[] {'.','*','.','.','.'},
        new char[] {'.','*','*','.','.'},
        new char[] {'.','.','.','.','.'}
        };

        Assert.That(expected, Is.EqualTo(result));
    }

    [Test]
    public void Sample3_4x7_k5()
    {
        int n = 4, m = 7;
        char[][] grid = new char[][]
        {
        new char[] {'*','.','*','.','*','.','*'},
        new char[] {'.','*','.','*','.','*','.'},
        new char[] {'*','.','*','.','*','.','*'},
        new char[] {'.','*','.','*','.','*','.'}
        };

        int k = 5;
        char[][] result = grid;
        for (int gen = 0; gen < k; gen++)
            result = GameOfLife.CalculateNextGeneration(result, n, m);

        char[][] expected = new char[][]
        {
        new char[] {'.','.','.','.','.','.','.'},
        new char[] {'.','.','.','.','.','.','.'},
        new char[] {'.','.','.','.','.','.','.'},
        new char[] {'.','.','.','.','.','.','.'}
        };

        Assert.That(expected, Is.EqualTo(result));
    }
}

