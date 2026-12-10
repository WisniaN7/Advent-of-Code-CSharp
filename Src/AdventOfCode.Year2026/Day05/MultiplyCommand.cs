namespace AdventOfCode.Year2026.Day05;

public readonly struct MultiplyCommand(int multiplier) : ICommand {
    public int Execute(int currentValue) {
        int result = currentValue * multiplier;
        return result < 9999 ? result : currentValue;
    }

    public override string ToString() => $"[*{multiplier}]";
}