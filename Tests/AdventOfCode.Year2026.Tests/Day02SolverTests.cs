using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026.Tests;

public class Day02SolverTests {
    [Theory]
    [InlineData("obbvb", "16")]
    [InlineData("roygbv", "11")]
    [InlineData("vbgyor", "30")]
    [InlineData("vvvvvv", "35")]
    public async Task Part1_ReturnsExpectedResult(string input, string expected) {
        var inputReader = new ConstantInputReader([input]);
        var solver = new Day02Solver(inputReader);
        Assert.Equal(expected, await solver.Part1());
    }
    
    [Theory]
    [InlineData("rybryb", "32")]
    [InlineData("vrvbvg", "33")]
    [InlineData("groovyyoyo", "55")]
    [InlineData("roygbvroygbvroygbv", "103")]
    public async Task Part2_ReturnsExpectedResult(string input, string expected) {
        var inputReader = new ConstantInputReader([input]);
        var solver = new Day02Solver(inputReader);
        Assert.Equal(expected, await solver.Part2());
    }
}