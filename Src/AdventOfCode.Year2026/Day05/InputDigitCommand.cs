namespace AdventOfCode.Year2026.Day05;

public readonly struct InputDigitCommand(int digit) : ICommand {
    public int Execute(int currentValue) {
        int result = currentValue * 10 + digit;
        return result < 9999 ? result : currentValue;
    }

    public override string ToString() => $"[{digit}]";
}