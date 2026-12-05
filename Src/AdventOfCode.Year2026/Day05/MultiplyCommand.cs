namespace AdventOfCode.Year2026.Day05;

public struct MultiplyCommand : ICommand {
    private readonly int _multiplier;
    
    public MultiplyCommand(int multiplier) {
        _multiplier = multiplier;
    }
    
    public int Execute(int currentValue) {
        int result = currentValue * _multiplier;
        return result < 9999 ? result : currentValue;
    }

    public override string ToString() => $"[*{_multiplier}]";
}