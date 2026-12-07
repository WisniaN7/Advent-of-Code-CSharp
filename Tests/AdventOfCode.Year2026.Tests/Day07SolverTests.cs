using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026.Tests;

public class Day07SolverTests {
    [Theory]
    [InlineData("Day07.txt", "10185,13797")]
    public async Task Part1_ReturnsExpectedResult(string inputFilePath, string answer) {
        var inputReader = new FileInputReader(inputFilePath);
        var solver = new Day07Solver(inputReader);
        Assert.Equal(answer, await solver.Part1());
    }
}