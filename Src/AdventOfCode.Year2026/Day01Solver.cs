using AdventOfCode.Common;
using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026;

public class Day01Solver : DaySolver {
    public Day01Solver(IInputReader inputReader) : base(inputReader, 2026, 1) { }

    protected override string Part1(string[] lines) {
        IEnumerable<int> ids = lines.Select(int.Parse);
        SortedDictionary<int, int> idFrequencies = new();

        foreach (int id in ids) {
            if (!idFrequencies.TryAdd(id, 1)) {
                idFrequencies[id]++;
            }
        }

        int result = idFrequencies.OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1, (acc, kvp) => acc * kvp.Key);
        
        return result.ToString();
    }

    protected override string Part2(string[] lines) {
        IEnumerable<int> ids = lines.Select(int.Parse);
        SortedDictionary<int, int> idFrequencies = new();

        foreach (int id in ids) {
            if (!idFrequencies.TryAdd(id, 1)) {
                idFrequencies[id]++;
            }
        }

        int result = idFrequencies.OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1, (acc, kvp) => acc * kvp.Key);
        
        return result.ToString();
    }
}