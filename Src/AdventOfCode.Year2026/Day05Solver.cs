using AdventOfCode.Common;
using AdventOfCode.Common.InputReaders;
using AdventOfCode.Year2026.Day05;

namespace AdventOfCode.Year2026;

public class Day05Solver : DaySolver {
    public Day05Solver(IInputReader inputReader) : base(inputReader, 2026, 5) { }

    protected override string Part1(string[] lines) {
        ICommand[] commands = GetCommands(lines);
        HashSet<int> uniqueNumbers = [];

        foreach (ICommand commandA in commands) {
            int numberA = commandA.Execute(0);
            
            foreach (ICommand commandB in commands) {
                int numberB = commandB.Execute(numberA);
                
                foreach (ICommand commandC in commands) {
                    int numberC = commandC.Execute(numberB);
                    uniqueNumbers.Add(numberC);
                }
            }
        }
        
        return uniqueNumbers.Sum().ToString();
    }

    protected override string Part2(string[] lines) {
        ICommand[] commands = GetCommands(lines);
        Queue<(int, ICommand)> commandQueue = new(commands.Select(c => (0, c)));
        HashSet<int> uniqueNumbers = [];

        while (commandQueue.Count > 0) {
            (int state, ICommand command) = commandQueue.Dequeue();
            int result = command.Execute(state);

            if (result == state || uniqueNumbers.Contains(result)) continue;

            foreach (ICommand c in commands)
                commandQueue.Enqueue((result, c));   
            
            uniqueNumbers.Add(result);
        }

        return uniqueNumbers.Sum().ToString();
    }

    private static ICommand[] GetCommands(string[] lines) {
        string line = lines[0];

        string[] buttons = line.Split(' ').Select(s => s.Trim('[', ']')).ToArray();
        ICommand[] commands = new ICommand[buttons.Length];

        for (var index = 0; index < buttons.Length; index++)
            commands[index] = ParseButton(buttons[index]);

        return commands;
    }

    private static ICommand ParseButton(string button) {
        if (button.StartsWith('*'))
            return new MultiplyCommand(int.Parse(button[1..]));

        if (button.StartsWith('/'))
            return new DivideCommand(int.Parse(button[1..]));

        if (button.Contains("->")) {
            string[] parts = button.Split("->");
            return new ReplaceCommand(int.Parse(parts[0]), int.Parse(parts[1]));
        }

        if (button == "oct")
            return new OctalCommand();

        if (button == "bksp")
            return new BackspaceCommand();

        return new InputDigitCommand(int.Parse(button));
    }
}