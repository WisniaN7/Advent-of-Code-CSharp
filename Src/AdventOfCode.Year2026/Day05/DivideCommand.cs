namespace AdventOfCode.Year2026.Day05;

public readonly struct DivideCommand(int divisor) : ICommand {
    public int Execute(int currentValue) => currentValue / divisor;
    public override string ToString() => $"[/{divisor}]";
}