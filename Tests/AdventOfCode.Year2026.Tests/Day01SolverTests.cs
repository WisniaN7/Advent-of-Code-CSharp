using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026.Tests;

public class Day01SolverTests {
    [Fact]
    public async Task Part1_ReturnsExpectedResult() {
        var inputReader = new FileInputReader("Day01.txt");
        var solver = new Day01Solver(inputReader);
        Assert.Equal("186276", await solver.Part1());
    }
    
    [Fact]
    public async Task Part2_ReturnsExpectedResult() {
        var inputReader = new FileInputReader("Day01.txt");
        var solver = new Day01Solver(inputReader);
        Assert.Equal("193050", await solver.Part2());
    }
}