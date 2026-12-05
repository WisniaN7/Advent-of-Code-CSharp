using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026.Tests;

public class Day05SolverTests {
    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", "4268")]
    public async Task Part1_ReturnsExpectedResult(string input, string answer) {
        var inputReader = new ConstantInputReader([input]);
        var solver = new Day05Solver(inputReader);
        Assert.Equal(answer, await solver.Part1());
    }
    
    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", "35332647")]
    public async Task Part2_ReturnsExpectedResult(string input, string answer) {
        var inputReader = new ConstantInputReader([input]);
        var solver = new Day05Solver(inputReader);
        Assert.Equal(answer, await solver.Part2());
    }
}