using System.Diagnostics;
using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Common;

public abstract class DaySolver {
    protected readonly IInputReader _inputReader;
    public readonly int year;
    public readonly int day;
    
    protected DaySolver(IInputReader inputReader, int year, int day) {
        _inputReader = inputReader;
        this.year = year;
        this.day = day;
    }
    
    public async Task<string> Part1() {
        string[] input = await _inputReader.GetInput(year, day);
        return Part1(input);
    }
    
    public async Task<string> Part2()  {
        string[] input = await _inputReader.GetInput(year, day);
        return Part2(input);
    }
    
    protected abstract string Part1(string[] input);
    protected abstract string Part2(string[] input);
    
    public Task<string> MeasurePartPerformance(int part, out TimeSpan elapsed) {
        string[] input = _inputReader.GetInput(year, day).GetAwaiter().GetResult();
        var stopwatch = Stopwatch.StartNew();

        string result = part switch {
            1 => Part1(input),
            2 => Part2(input),
            _ => throw new ArgumentException($"Invalid part number: {part}. Must be 1 or 2.")
        };
        
        stopwatch.Stop();
        elapsed = stopwatch.Elapsed;
        return Task.FromResult(result);
    }
}