using System.Diagnostics.CodeAnalysis;

namespace AdventOfCode.Year2026.Day06;

public class Node(int id) : IEquatable<Node> {
    public readonly int id = id;
    public readonly List<Node> neighbours = new(4);
    public (int, int) position = (-1, -1);

    public void AddNeighbor(Node neighbor) {
        if (neighbours.Count >= 4)
            throw new InvalidOperationException($"Node {id} already has 4 neighbors.");
        
        if (!neighbours.Contains(neighbor))
            neighbours.Add(neighbor);
    }

    public override int GetHashCode() => id.GetHashCode();
    public bool Equals(Node? other) => other is not null && id == other.id;
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Node other && id == other.id;
    public override string ToString() => id.ToString();

    public static bool operator==(Node left, Node right) =>left.Equals(right);
    public static bool operator!=(Node left, Node right) =>!(left == right);
}