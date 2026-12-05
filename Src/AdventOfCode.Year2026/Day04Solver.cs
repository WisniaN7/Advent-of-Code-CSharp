using AdventOfCode.Common;
using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026;

public class Day04Solver : DaySolver {
    public Day04Solver(IInputReader inputReader) : base(inputReader, 2026, 4) { }

    protected override string Part1(string[] lines) {
        return lines.Sum(GetPatternLength).ToString();
    }
    
    protected override string Part2(string[] lines) {
        string line = string.Join("", lines);
        return GetPatternLength(line).ToString();
    }
    
    private static int GetPatternLength(string line) {
        for (var patternLength = 1; patternLength <= line.Length; patternLength++) {
            var pattern = new char[patternLength];
            var isValid = true;
                
            for (var j = 0; j < line.Length; j++) {
                if (line[j] == '?') continue;
                int patternIndex = j % patternLength;
                    
                if (pattern[patternIndex] == line[j]) continue;

                if (pattern[patternIndex] == (char)0) {
                    pattern[patternIndex] = line[j];
                } else {
                    isValid = false;
                    break;
                }
            }

            if (!isValid) continue;
            return patternLength;
        }

        throw new InvalidOperationException("No valid pattern found");
    }
}