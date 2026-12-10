using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026.Tests;

public class Day10SolverTests {
    [Theory]
    [InlineData("Day10.txt",48384)]
    public async Task Part1_ReturnsExpectedResult(string filePath, int answer) {
        var inputReader = new FileInputReader(filePath);
        var solver = new Day10Solver(inputReader);
        Assert.Equal(answer.ToString(), await solver.Part1());
    }
    
    [Theory]
    [InlineData("Day10.txt",21 * 16 * 34)]
    public async Task Part2_ReturnsExpectedResult(string filePath, int answer) {
        var inputReader = new FileInputReader(filePath);
        var solver = new Day10Solver(inputReader);
        Assert.Equal(answer.ToString(), await solver.Part2());
    }
}