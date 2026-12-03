using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026.Tests;

public class Day03SolverTests {
    [Theory]
    [InlineData("Day03/Part1/Answer01/Example1.txt", "1")]
    [InlineData("Day03/Part1/Answer01/Example2.txt", "1")]
    [InlineData("Day03/Part1/Answer01/Example3.txt", "1")]
    [InlineData("Day03/Part1/Answer01/Example4.txt", "1")]
    [InlineData("Day03/Part1/Answer02/Example5.txt", "2")]
    [InlineData("Day03/Part1/Answer02/Example6.txt", "2")]
    [InlineData("Day03/Part1/Answer02/Example7.txt", "2")]
    [InlineData("Day03/Part1/Answer02/Example8.txt", "2")]
    [InlineData("Day03/Part1/Answer05/Example9.txt", "5")]
    [InlineData("Day03/Part1/Answer30/Example10.txt", "30")]
    public async Task Part1_ReturnsExpectedResult(string fileInput, string answer) {
        var inputReader = new FileInputReader(fileInput);
        var solver = new Day03Solver(inputReader);
        Assert.Equal(answer, await solver.Part1());
    }
    
    [Theory]
    [InlineData("Day03/Part2/Answer001/Example1.txt", "1")]
    [InlineData("Day03/Part2/Answer001/Example2.txt", "1")]
    [InlineData("Day03/Part2/Answer001/Example3.txt", "1")]
    [InlineData("Day03/Part2/Answer001/Example4.txt", "1")]
    [InlineData("Day03/Part2/Answer006/Example5.txt", "6")]
    [InlineData("Day03/Part2/Answer006/Example6.txt", "6")]
    [InlineData("Day03/Part2/Answer005/Example7.txt", "5")]
    [InlineData("Day03/Part2/Answer196/Example8.txt", "196")]
    public async Task Part2_ReturnsExpectedResult(string fileInput, string answer) {
        var inputReader = new FileInputReader(fileInput);
        var solver = new Day03Solver(inputReader);
        Assert.Equal(answer, await solver.Part2());
    }
}