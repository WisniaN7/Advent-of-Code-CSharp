using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Common;

public abstract class DaySolver {
    protected readonly IInputReader _inputReader;
    
    protected DaySolver(IInputReader inputReader) {
        _inputReader = inputReader;
    }
    
    public abstract Task<string> Part1();
    public abstract Task<string> Part2();
}