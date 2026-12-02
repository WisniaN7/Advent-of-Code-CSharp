namespace AdventOfCode.Common.InputReaders;

public interface IInputReader {
    Task<string[]> GetInput(int year, int day);
}