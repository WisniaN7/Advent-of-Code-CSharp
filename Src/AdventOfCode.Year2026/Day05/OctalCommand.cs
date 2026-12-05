namespace AdventOfCode.Year2026.Day05;

public struct OctalCommand : ICommand {
    public int Execute(int currentValue) {
        var octalString = Convert.ToString(currentValue, 8);
        int result =  int.Parse(octalString);
        return result < 9999 ? result : currentValue;
    }
    
    public override string ToString() => "[oct]";
}