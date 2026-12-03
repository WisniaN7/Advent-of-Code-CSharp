using AdventOfCode.Common;
using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026;

public class Day03Solver : DaySolver {
    public Day03Solver(IInputReader inputReader) : base(inputReader) { }

    public override async Task<string> Part1() {
        string[] lines = await _inputReader.GetInput(2026, 3);
        bool[,] grid = ParseInput(lines);

        var squares = 0;

        for (var row = 0; row < grid.GetLength(0); row++)
        for (var column = 0; column < grid.GetLength(1); column++)
        for (var diagonal = 1; diagonal < grid.GetLength(0) - row && diagonal < grid.GetLength(1) - column; diagonal++) {
            if (!grid[row, column]) continue;
            if (!grid[row + diagonal, column]) continue;
            if (!grid[row, column + diagonal]) continue;
            if (!grid[row + diagonal, column + diagonal]) continue;
            squares++;
        }

        return squares.ToString();
    }

    public override async Task<string> Part2() {
        string[] lines = await _inputReader.GetInput(2026, 3);
        bool[,] grid = ParseInput(lines);

        var squares = 0;

        for (var row = 0; row < grid.GetLength(0); row++)
        for (var column = 0; column < grid.GetLength(1); column++)
        for (var diagonal = 1; diagonal < grid.GetLength(0) - row && diagonal < grid.GetLength(1) - column; diagonal++)
        for (int rotation = 0; rotation < diagonal; rotation++) {
            bool topLeft = grid[row, column + rotation];
            bool topRight = grid[row + rotation, column + diagonal];
            bool bottomLeft = grid[row + diagonal - rotation, column];
            bool bottomRight = grid[row + diagonal, column + diagonal - rotation];
            if (!topLeft || !topRight || !bottomLeft || !bottomRight) continue;
            squares++;
        }

        return squares.ToString();
    }

    private static bool[,] ParseInput(string[] lines) {
        var grid = new bool[lines.Length, lines[0].Length];

        for (var row = 0; row < lines.Length; row++)
        for (var column = 0; column < lines[row].Length; column++)
            grid[row, column] = lines[row][column] == '#';

        return grid;
    }
}