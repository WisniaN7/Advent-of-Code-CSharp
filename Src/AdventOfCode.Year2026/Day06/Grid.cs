namespace AdventOfCode.Year2026.Day06;

public class Grid<T> {
    private readonly List<List<T>> _grid = [[]];

    public int Width => _grid[0].Count;
    public int Height => _grid.Count;

    public T this[int x, int y] {
        get => GetElement(x, y);
        set => SetElement(x, y, value);
    }

    public T GetElement(int x, int y) {
        if (x < 0 || y < 0 || x >= _grid[0].Count || y >= _grid.Count)
            throw new IndexOutOfRangeException();

        return _grid[y][x];
    }

    public void SetElement(int x, int y, T value) {
        if (x < 0 || y < 0)
            throw new IndexOutOfRangeException();

        while (y >= _grid.Count)
            _grid.Add([..new T[_grid[0].Count]]);

        while (x >= _grid[y].Count)
            _grid[y].Add(default!);

        _grid[y][x] = value;
    }

    public void PrintGrid() {
        foreach (List<T> row in _grid)
            Console.WriteLine(string.Join(" | ", row.Select(n => n is null ? "null" : n.ToString()!.PadRight(4))));
    }
}