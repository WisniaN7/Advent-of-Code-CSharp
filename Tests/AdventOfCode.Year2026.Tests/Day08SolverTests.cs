using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026.Tests;

public class Day08SolverTests {
    [Theory]
    [InlineData("abcde", 60, 8, "dceacbed")]
    public async Task Part1_ReturnsExpectedResult(string seed, int startIndex, int length, string answer) {
        string[] input = [
            $"Seed: {seed}",
            $"Password start: {startIndex}",
            $"Password length: {length}"
        ];
        
        var inputReader = new ConstantInputReader(input);
        var solver = new Day08Solver(inputReader);
        Assert.Equal(answer, await solver.Part1());
    }
    
    [Theory]
    [InlineData("abcde", 60, 8, "edebcaac")]
    public async Task Part2_ReturnsExpectedResult(string seed, int startIndex, int length, string answer) {
        string[] input = [
            $"Seed: {seed}",
            $"Password start: {startIndex}",
            $"Password length: {length}"
        ];
        
        var inputReader = new ConstantInputReader(input);
        var solver = new Day08Solver(inputReader);
        Assert.Equal(answer, await solver.Part2());
    }
}