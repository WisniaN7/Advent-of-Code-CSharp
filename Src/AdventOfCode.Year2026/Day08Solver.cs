using System.Text;
using AdventOfCode.Common;
using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026;

public class Day08Solver : DaySolver {
    public Day08Solver(IInputReader inputReader) : base(inputReader, 2026, 8) { }

    protected override string Part1(string[] lines) {
        string seed = lines[0].Split(':', StringSplitOptions.TrimEntries)[1];
        int startIndex = int.Parse(lines[1].Split(':', StringSplitOptions.TrimEntries)[1]);
        int length = int.Parse(lines[2].Split(':', StringSplitOptions.TrimEntries)[1]);

        for (var i = 1; seed.Length <= startIndex + length; i++)
            seed += new string(seed.Substring(i - 1, i).Reverse().ToArray());

        return seed.Substring(startIndex - 1, length);
    }

    protected override string Part2(string[] lines) {
        string seed = lines[0].Split(':', StringSplitOptions.TrimEntries)[1];
        long startIndex = int.Parse(lines[1].Split(':', StringSplitOptions.TrimEntries)[1]) + 100_000_000_000_000;
        int length = int.Parse(lines[2].Split(':', StringSplitOptions.TrimEntries)[1]);
        StringBuilder password = new();

        for (long i = startIndex - 1; i  < startIndex + length - 1; i ++) {
            long pwdChar = i;
            
            while (pwdChar >= seed.Length) {
                long m = pwdChar - seed.Length;
                var n = (long)Math.Floor((1 + Math.Sqrt(1 + 8 * m)) / 2);
                long j = m - n * (n - 1) / 2;

                pwdChar = 2 * n - 2 - j;
            }

            password.Append(seed[(int)pwdChar]);
        }

        return password.ToString();
    }
}