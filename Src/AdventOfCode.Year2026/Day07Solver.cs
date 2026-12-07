using AdventOfCode.Common;
using AdventOfCode.Common.InputReaders;
using AdventOfCode.Year2026.Day07;

namespace AdventOfCode.Year2026;

public class Day07Solver : DaySolver {
    public Day07Solver(IInputReader inputReader) : base(inputReader, 2026, 7) { }

    protected override string Part1(string[] lines) {
        Dictionary<string, IPoint?> map = new();

        foreach (string line in lines)
            ParsePoint(line, map);

        if (!map.TryGetValue("SHOVEL", out IPoint? shovelPoint))
            throw new ArgumentException("SHOVEL point not found");
        
        Console.WriteLine($"Shovel is known: {shovelPoint?.Known}");
        return $"{shovelPoint?.X},{shovelPoint?.Y}";
    }

    protected override string Part2(string[] lines) {
        Dictionary<string, IPoint?> map = new();

        foreach (string line in lines)
            ParsePoint(line, map);

        if (!map.TryGetValue("X", out IPoint? xPoint))
            throw new ArgumentException("X point not found");
        
        Console.WriteLine($"X is known: {xPoint?.Known}");
        return $"{xPoint?.X},{xPoint?.Y}";
    }
    
    private static void ParsePoint(string line, Dictionary<string, IPoint?> map) {
        string[] parts = line.Split([' ', ','], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        string id = parts[0];
        
        if (parts[2] == "at") {
            var point = new Point(id, int.Parse(parts[3]), int.Parse(parts[4]));
            map[id] = point;
            return;
        }
        
        if (parts[2] == "between") {
            string point1Id = parts[3]; 
            string point2Id = parts[5]; 
            var point = new BetweenPoint(id, point1Id, point2Id, map);
            map[id] = point;
            return;
        }
        
        if (parts[4] == "from") {
            string referencePointId = parts[5]; 
            var point = new DeltaPoint(id, referencePointId, int.Parse(parts[2]), int.Parse(parts[3]), map);
            map[id] = point;
            return;
        }
        
        throw new ArgumentException($"Unknown point {id}");
    }
}