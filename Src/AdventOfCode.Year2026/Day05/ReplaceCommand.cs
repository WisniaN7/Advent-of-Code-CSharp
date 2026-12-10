namespace AdventOfCode.Year2026.Day05;

public readonly struct ReplaceCommand(int digitToReplace, int replacementDigit) : ICommand {
    public int Execute(int currentValue) {
        string replaced = currentValue.ToString().Replace(digitToReplace.ToString(), replacementDigit.ToString());
        return int.Parse(replaced);
    }
    
    public override string ToString() => $"[{digitToReplace}->{replacementDigit}]";
}