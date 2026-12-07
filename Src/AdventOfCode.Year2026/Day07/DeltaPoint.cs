namespace AdventOfCode.Year2026.Day07;

public class DeltaPoint(string id, string referencePointId, int x, int y, Dictionary<string, IPoint?> map) : IPoint {
    public string Id => id;
    public int X =>  ReferencePoint?.X + x ?? 0;
    public int Y => ReferencePoint?.Y + y ?? 0;
    public bool Known => ReferencePoint is { Known: true };
    
    private IPoint? ReferencePoint => map.GetValueOrDefault(referencePointId, null);

    public override string ToString() => $"{Id} is {x},{y} from {ReferencePoint?.Id} ({X},{Y})";
}