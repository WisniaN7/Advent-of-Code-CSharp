namespace AdventOfCode.Year2026.Day07;

public interface IPoint {
    public string Id { get; }
    int X { get; }
    int Y { get; }
    bool Known { get; }
}