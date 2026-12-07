using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026.Tests;

public class Day06SolverTests {
    [Theory]
    [InlineData("Day06.txt", "6")]
    public async Task Part1_ReturnsExpectedResult(string inputFilePath, string answer) {
        var inputReader = new FileInputReader(inputFilePath);
        var solver = new Day06Solver(inputReader);
        Assert.Equal(answer, await solver.Part1());
    }
    
    [Theory]
    [InlineData("Day06.txt", "35332647")]
    public async Task Part2_ReturnsExpectedResult(string inputFilePath, string answer) {
        var inputReader = new FileInputReader(inputFilePath);
        
        var solver = new Day06Solver(inputReader) {
            Light1 = (11, 20),
            Light2 = (10, 22),
            Light3 = (12, 20)
        };

        Assert.Equal(answer, await solver.Part2());
    }
}