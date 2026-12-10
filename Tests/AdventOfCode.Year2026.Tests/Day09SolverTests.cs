using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026.Tests;

public class Day09SolverTests {
    [Theory]
    [InlineData("Day09/Example1.txt","50104")]
    [InlineData("Day09/Example2.txt","290521")]
    [InlineData("Day09/Example3.txt","1853455")]
    public async Task Part1_ReturnsExpectedResult(string filePath, string answer) {
        var inputReader = new FileInputReader(filePath);
        var solver = new Day09Solver(inputReader);
        Assert.Equal(answer, await solver.Part1());
    }
    
    [Theory]
    [InlineData("Day09/Example2.txt","662985")]
    [InlineData("Day09/Example3.txt","2663193")]
    public async Task Part2_ReturnsExpectedResult(string filePath, string answer) {
        var inputReader = new FileInputReader(filePath);
        var solver = new Day09Solver(inputReader);
        Assert.Equal(answer, await solver.Part2());
    }
}