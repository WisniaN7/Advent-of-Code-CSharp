using AdventOfCode.Common;
using AdventOfCode.Common.Helpers;
using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026;

public class Day09Solver : DaySolver {
    private readonly Dictionary<char, Direction> _traceConnections = new() {
        { '|', Direction.Up | Direction.Down },
        { '-', Direction.Left | Direction.Right },
        { 'F', Direction.Down | Direction.Right },
        { '7', Direction.Down | Direction.Left },
        { 'L', Direction.Up | Direction.Right },
        { 'J', Direction.Up | Direction.Left },
    };

    public Day09Solver(IInputReader inputReader) : base(inputReader, 2026, 9) { }

    protected override string Part1(string[] lines) {
        char[,] grid = ParseInput(lines);

        bool changed;

        do {
            changed = false;

            for (var row = 0; row < grid.GetLength(0); row++)
            for (var col = 0; col < grid.GetLength(1); col++) {
                if (grid[row, col] != '.') continue;

                var required = Direction.None;
                var forbidden = Direction.None;

                CheckNeighbor(row - 1, col, Direction.Up, Direction.Down, grid, ref forbidden, ref required);
                CheckNeighbor(row + 1, col, Direction.Down, Direction.Up, grid, ref forbidden, ref required);
                CheckNeighbor(row, col - 1, Direction.Left, Direction.Right, grid, ref forbidden, ref required);
                CheckNeighbor(row, col + 1, Direction.Right, Direction.Left, grid, ref forbidden, ref required);

                var candidates = _traceConnections
                    .Where(x => (x.Value & required) == required && (x.Value & forbidden) == Direction.None)
                    .ToList();

                if (candidates.Count != 1) continue;
                grid[row, col] = candidates[0].Key;
                changed = true;
            }
        } while (changed);

        return CalculatePrintTime(grid).ToString();
    }

    private void CheckNeighbor(int row, int col, Direction currentDirection, Direction neighborDirection, char[,] grid, ref Direction forbidden, ref Direction required) {
        if (row < 0 || row >= grid.GetLength(0) || col < 0 || col >= grid.GetLength(1)) {
            forbidden |= currentDirection;
            return;
        }

        char neighbor = grid[row, col];
        if (neighbor == '.') return;

        if (neighbor == '#') {
            forbidden |= currentDirection;
            return;
        }

        if (_traceConnections[neighbor].HasFlag(neighborDirection))
            required |= currentDirection;
        else
            forbidden |= currentDirection;
    }

    protected override string Part2(string[] lines) {
        return string.Empty;
    }

    private static char[,] ParseInput(string[] lines) {
        var grid = new char[lines.Length, lines[0].Length];

        for (var i = 0; i < lines.Length; i++)
        for (var j = 0; j < lines[i].Length; j++)
            grid[i, j] = lines[i][j];

        return grid;
    }

    private static long CalculatePrintTime(char[,] grid) {
        Dictionary<char, int> tracePrintTimes = new() { { '|', 2 }, { '-', 3 }, { 'F', 5 }, { '7', 7 }, { 'L', 11 }, { 'J', 13 }, };
        long printTime = 0;

        for (var row = 0; row < grid.GetLength(0); row++)
        for (var col = 0; col < grid.GetLength(1); col++)
            if (tracePrintTimes.TryGetValue(grid[row, col], out int tracePrintTime))
                printTime += (1 + row + (col * 1000)) * tracePrintTime;

        return printTime;
    }
}