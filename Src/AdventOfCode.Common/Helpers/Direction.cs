namespace AdventOfCode.Common.Helpers;

[Flags]
public enum Direction {
    All = Up | Down | Left | Right,
    None = 0,
    Up = 1 << 0,
    Down = 1 << 1,
    Left = 1 << 2,
    Right = 1 << 3,
}

public static class DirectionExtensions {
    public static Direction Opposite(this Direction direction) => direction switch {
        Direction.Up => Direction.Down,
        Direction.Down => Direction.Up,
        Direction.Left => Direction.Right,
        Direction.Right => Direction.Left,
        _ => throw new ArgumentOutOfRangeException(nameof(direction), $"Invalid direction: {direction}")
    };
}