namespace AdventOfCode.Year2026.Day05;

public struct BackspaceCommand : ICommand {
    public int Execute(int currentValue) => currentValue / 10;
    public override string ToString() => "[bksp]";
}