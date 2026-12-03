using AdventOfCode.Common;
using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026;

public class Day02Solver : DaySolver {
    private readonly Dictionary<char, int> _waypointToIndex = new() { { 'r', 0 }, { 'o', 1 }, { 'y', 2 }, { 'g', 3 }, { 'b', 4 }, { 'v', 5 } };

    public Day02Solver(IInputReader inputReader) : base(inputReader) { }

    public override async Task<string> Part1() {
        string[] lines = await _inputReader.GetInput(2026, 2);
        string instructions = lines[0];
        var distance = 0;
        var currentWaypoint = 'r';

        foreach (char c in instructions) {
            distance += CalculateDistance(currentWaypoint, c);
            currentWaypoint = c;
        }

        return distance.ToString();
    }

    public override async Task<string> Part2() {
        string[] lines = await _inputReader.GetInput(2026, 2);
        string instructions = lines[0];
        Dictionary<char, int> waypointToDistance = new() { { 'r', 6 }, { 'o', 1 }, { 'y', 2 }, { 'g', 3 }, { 'b', 4 }, { 'v', 5 } };
        var waypointBuckets = new int[6];

        foreach (char c in instructions) {
            int waypointIndex = waypointToDistance[c];
            waypointBuckets[waypointIndex - 1]++;
        }

        var distance = 0;
        var currentWaypoint = 'r';
        const string ORDER = "oygbvr";

        for (int index = waypointBuckets.Length - 1; index >= 0; index--) {
            int waypointCount = waypointBuckets[index];
            if (waypointCount == 0) continue;

            char waypoint = ORDER[index];
            int distanceToWaypoint = CalculateDistance(currentWaypoint, waypoint);
            distance += distanceToWaypoint;
            distance += Math.Max((waypointCount - 1) * 6, 0);
            currentWaypoint = waypoint;
        }

        return distance.ToString();
    }

    private int CalculateDistance(char from, char to) {
        int fromIndex = _waypointToIndex[from];
        int toIndex = _waypointToIndex[to];
        int delta = toIndex - fromIndex;

        if (delta <= 0)
            delta += _waypointToIndex.Count;

        return delta;
    }
}