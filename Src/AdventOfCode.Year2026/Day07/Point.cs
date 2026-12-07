namespace AdventOfCode.Year2026.Day07;

public class Point(string id, int x, int y) : IPoint {
    public string Id => id;
    public int X { get; } = x;
    public int Y { get; } = y;
    public bool Known => true;

    public override string ToString() => $"{Id} is at {X},{Y}";
}