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
    
    public Task<string> MeasurePartPerformance(Func<Task<string>> action, out TimeSpan elapsed) {
        var stopwatch = Stopwatch.StartNew();
        string result = action().GetAwaiter().GetResult();
        stopwatch.Stop();
        elapsed = stopwatch.Elapsed;
        return Task.FromResult(result);
    }
}