namespace AdventOfCode.Year2026.Day07;

public class BetweenPoint(string id, string point1Id, string point2Id, Dictionary<string, IPoint?> map) : IPoint {
    public string Id => id;
    public int X => (Point1?.X + Point2?.X) / 2 ?? 0;
    public int Y => (Point1?.Y + Point2?.Y) / 2 ?? 0;
    public bool Known => Point1 is { Known: true } && Point2 is { Known: true };
    
    private IPoint? Point1 => map.GetValueOrDefault(point1Id, null);
    private IPoint? Point2 => map.GetValueOrDefault(point2Id, null);
    
    public override string ToString() => $"{Id} is between {Point1?.Id} and {Point2?.Id} ({X},{Y})";
}