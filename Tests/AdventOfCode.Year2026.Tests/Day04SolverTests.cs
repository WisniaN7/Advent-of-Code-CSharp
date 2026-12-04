using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026.Tests;

public class Day04SolverTests {
    [Theory]
    [InlineData("rgbrgbrgbr", "3")]
    [InlineData("?rv", "2")]
    [InlineData("o??v???y", "5")]
    [InlineData("??bg?v??", "4")]
    [InlineData("??b?????", "1")]
    [InlineData("???", "1")]
    public async Task Part1_ReturnsExpectedResult(string input, string answer) {
        var inputReader = new ConstantInputReader([input]);
        var solver = new Day04Solver(inputReader);
        Assert.Equal(answer, await solver.Part1());
    }
    
    [Theory]
    [InlineData("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", "16")]
    public async Task Part2_ReturnsExpectedResult(string input, string answer) {
        var inputReader = new ConstantInputReader([input]);
        var solver = new Day04Solver(inputReader);
        Assert.Equal(answer, await solver.Part2());
    }
}