using AdventOfCode.Common;
using AdventOfCode.Common.Helpers;
using AdventOfCode.Common.InputReaders;
using AdventOfCode.Year2026.Day06;

namespace AdventOfCode.Year2026;

public class Day06Solver : DaySolver {
    public (int x, int y) Light1 { private get; set; } = (47, 30);
    public (int x, int y) Light2 { private get; set; } = (29, 59);
    public (int x, int y) Light3 { private get; set; } = (56, 35);

    public Day06Solver(IInputReader inputReader) : base(inputReader, 2026, 6) { }

    protected override string Part1(string[] lines) {
        HashSet<Node> nodes = BuildNeighborGraph(lines);
        Node cornerNode = nodes.First(node => node.neighbours.Count == 2);

        Queue<(int, int)> queue = new();

        Grid<Node> grid = new() {
            [0, 0] = cornerNode,
            [1, 0] = cornerNode.neighbours[0],
            [0, 1] = cornerNode.neighbours[1],
        };

        cornerNode.position = (0, 0);
        grid[1, 0].position = (1, 0);
        grid[0, 1].position = (0, 1);

        queue.Enqueue((1, 0));
        var diag = 1;

        while (queue.Count > 0) {
            (int x, int y) = queue.Dequeue();
            Node current;

            try {
                current = grid[x, y];
            } catch (Exception) {
                // I hate it, but it works
                break;
            }

            if (x - 1 < 0) {
                TryOrientLastNeighbor(current, grid, x, y, Direction.Down);
                diag++;
                queue.Enqueue((diag, 0));
                continue;
            }

            Node diagNode = grid[x - 1, y + 1];
            IEnumerable<Node> common = current.neighbours.Intersect(diagNode.neighbours);

            foreach (Node neighbor in common) {
                if (neighbor.position != (-1, -1)) continue;
                grid[x, y + 1] = neighbor;
                neighbor.position = (x, y + 1);
            }

            TryOrientLastNeighbor(current, grid, x, y, Direction.Right);
            queue.Enqueue(diagNode.position);
        }
        
        int midX = grid.Width / 2;
        int midY = grid.Height / 2;
        Node midNode = grid[midX, midY];
        
        return midNode.id.ToString();
    }

    protected override string Part2(string[] lines) {

        return string.Empty;
    }

    private static void TryOrientLastNeighbor(Node current, Grid<Node> grid, int x, int y, Direction direction) {
        List<Node> unorientedNeighbors = current.neighbours.Where(n => n.position == (-1, -1)).ToList();
        if (unorientedNeighbors.Count != 1) return;

        Node neighbor = unorientedNeighbors[0];

        switch (direction) {
            case Direction.Right:
                grid[x + 1, y] = neighbor;
                neighbor.position = (x + 1, y);
                break;
            case Direction.Left:
                grid[x - 1, y] = neighbor;
                neighbor.position = (x - 1, y);
                break;
            case Direction.Up:
                grid[x, y - 1] = neighbor;
                neighbor.position = (x, y - 1);
                break;
            case Direction.Down:
                grid[x, y + 1] = neighbor;
                neighbor.position = (x, y + 1);
                break;
            case Direction.None:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
        }
    }

    private static HashSet<Node> BuildNeighborGraph(string[] lines) {
        HashSet<Node> nodes = [];

        foreach (string line in lines) {
            string[] parts = line.Split('-');
            int id = int.Parse(parts[0]);

            if (!nodes.TryGetValue(new Node(id), out Node node)) {
                node = new Node(id);
                nodes.Add(node);
            }

            IEnumerable<int> neighborIds = parts[1].Split(',').Select(int.Parse);

            foreach (int neighborId in neighborIds) {
                if (!nodes.TryGetValue(new Node(neighborId), out Node neighborNode)) {
                    neighborNode = new Node(neighborId);
                    nodes.Add(neighborNode);
                }

                node.AddNeighbor(neighborNode);
                neighborNode.AddNeighbor(node);
            }
        }

        return nodes;
    }
}