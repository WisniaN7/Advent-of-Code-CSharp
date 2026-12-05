namespace AdventOfCode.Year2026.Day05;

public struct ReplaceCommand : ICommand {
    private readonly int _digitToReplace;
    private readonly int _replacementDigit;
    
    public ReplaceCommand(int digitToReplace, int replacementDigit) {
        _digitToReplace = digitToReplace;
        _replacementDigit = replacementDigit;
    }

    public int Execute(int currentValue) {
        string replaced = currentValue.ToString().Replace(_digitToReplace.ToString(), _replacementDigit.ToString());
        return int.Parse(replaced);
    }
    
    public override string ToString() => $"[{_digitToReplace}->{_replacementDigit}]";
}