using System.Diagnostics;
using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Common;

public abstract class DaySolver {
    protected readonly IInputReader _inputReader;
    
    protected DaySolver(IInputReader inputReader) {
        _inputReader = inputReader;
    }
    
    public abstract Task<string> Part1();
    public abstract Task<string> Part2();
    
    public Task<string> MeasurePartPerformance(int part, out TimeSpan elapsed) {
        var stopwatch = Stopwatch.StartNew();
        
        Task<string> resultTask = part switch {
            1 => Part1(),
            2 => Part2(),
            _ => throw new ArgumentException("Part must be either 1 or 2.", nameof(part))
        };
        
        resultTask.Wait();
        stopwatch.Stop();
        
        elapsed = stopwatch.Elapsed;
        return resultTask;
    }
}