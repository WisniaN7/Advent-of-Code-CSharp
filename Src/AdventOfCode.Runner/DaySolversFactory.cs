using AdventOfCode.Common;
using AdventOfCode.Common.InputReaders;
using AdventOfCode.Year2026;

namespace AdventOfCode.Runner;

public class DaySolversFactory {
    private readonly IInputReader _inputReader;
    
    public DaySolversFactory(IInputReader inputReader) {
        _inputReader = inputReader;
    }
    
    public DaySolver CreateDaySolver(int year, int day) {
        (int year, int day) date = (year, day);

        return date switch {
            (2026, 01) => new Day01Solver(_inputReader),
            (2026, 02) => new Day02Solver(_inputReader),
            (2026, 03) => new Day03Solver(_inputReader),
            (2026, 04) => new Day04Solver(_inputReader),
            (2026, 05) => new Day05Solver(_inputReader),
            (2026, 06) => new Day06Solver(_inputReader),
            (2026, 07) => new Day07Solver(_inputReader),
            (2026, 08) => new Day08Solver(_inputReader),
            (2026, 09) => new Day09Solver(_inputReader),
            _ => throw new ArgumentException($"No solver found for year {year} and day {day}.")
        };
    }
}