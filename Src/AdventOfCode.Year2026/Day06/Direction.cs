namespace AdventOfCode.Year2026.Day06;

public enum Direction {
    None = -1,
    Up = 0,
    Down = 1,
    Left = 2,
    Right = 3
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