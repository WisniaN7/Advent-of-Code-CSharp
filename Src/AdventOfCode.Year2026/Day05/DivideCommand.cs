namespace AdventOfCode.Year2026.Day05;

public struct DivideCommand : ICommand {
    private readonly int _divisor;
    
    public DivideCommand(int divisor) {
        _divisor = divisor;
    }

    public int Execute(int currentValue) => currentValue / _divisor;
    public override string ToString() => $"[/{_divisor}]";
}