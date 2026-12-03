namespace AdventOfCode.Common.InputReaders;

public class ConstantInputReader : IInputReader {
    private readonly string[] _inputLines;

    public ConstantInputReader(string[] inputLines) {
        _inputLines = inputLines;
    }

    public Task<string[]> GetInput(int year, int day) => Task.FromResult(_inputLines);
}