namespace AdventOfCode.Year2026.Day05;

public struct InputDigitCommand : ICommand {
    private readonly int _digit;
    
    public InputDigitCommand(int digit) {
        _digit = digit;
    }

    public int Execute(int currentValue) {
        int result = currentValue * 10 + _digit;
        return result < 9999 ? result : currentValue;
    }

    public override string ToString() => $"[{_digit}]";
}