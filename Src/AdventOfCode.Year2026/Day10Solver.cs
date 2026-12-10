using AdventOfCode.Common;
using AdventOfCode.Common.InputReaders;

namespace AdventOfCode.Year2026;

public class Day10Solver(IInputReader inputReader) : DaySolver(inputReader, 2026, 10) {
    private readonly struct Region(bool[,] walkableTiles, List<(int x, int y)> robotPositions, List<(int x, int y)> shelterPositions) {
        public readonly bool[,] walkableTiles = walkableTiles;
        public readonly List<(int x, int y)> robotPositions = robotPositions;
        public readonly List<(int x, int y)> shelterPositions = shelterPositions;
    }

    protected override string Part1(string[] lines) {
        List<Region> regions = ParseInput(lines);
        long product = 1;

        foreach (Region region in regions) {
            var sum = 0;

            foreach ((int robotStartX, int robotStartY) in region.robotPositions) {
                int[,] distances = Dijkstra(region.walkableTiles, (robotStartX, robotStartY));
                var minDistance = int.MaxValue;
                
                foreach ((int shelterX, int shelterY) in region.shelterPositions) {
                    int distance = distances[shelterX, shelterY];
                    if (distance < minDistance) minDistance = distance;
                }
                
                sum += minDistance;
            }

            product *= sum;
        }

        return product.ToString();
    }

    protected override string Part2(string[] lines) {
        return string.Empty;
    }

    private static List<Region> ParseInput(string[] lines) {
        List<Region> regions = [];
        List<string[]> regionLines = [];

        for (int index = 0, regionStartIndex = 0; index < lines.Length; index++) {
            if (index == lines.Length - 1) {
                regionLines.Add(lines[regionStartIndex..(index + 1)]);
                break;
            }

            if (!string.IsNullOrEmpty(lines[index])) continue;

            if (index > regionStartIndex)
                regionLines.Add(lines[regionStartIndex..index]);

            regionStartIndex = index + 1;
        }

        foreach (string[] regionLine in regionLines) {
            int width = regionLine[0].Length;
            int height = regionLine.Length;
            bool[,] walkableTiles = new bool[width, height];
            List<(int x, int y)> robotPositions = [];
            List<(int x, int y)> shelterPositions = [];

            for (var y = 0; y < height; y++) {
                for (var x = 0; x < width; x++) {
                    char c = regionLine[y][x];
                    walkableTiles[x, y] = c != '#';
                    if (c == '@') robotPositions.Add((x, y));
                    if (c == 'S') shelterPositions.Add((x, y));
                }
            }

            regions.Add(new Region(walkableTiles, robotPositions, shelterPositions));
        }

        return regions;
    }

    private static int[,] Dijkstra(bool[,] walkableTiles, (int x, int y) start) {
        int width = walkableTiles.GetLength(0);
        int height = walkableTiles.GetLength(1);

        var distances = new int[width, height];
        var visited = new bool[width, height];

        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++) {
            distances[x, y] = int.MaxValue;
            visited[x, y] = false;
        }

        distances[start.x, start.y] = 0;

        while (true) {
            (int x, int y) current = (-1, -1);
            var minDistance = int.MaxValue;

            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++) {
                if (visited[x, y] || distances[x, y] >= minDistance) continue;
                minDistance = distances[x, y];
                current = (x, y);
            }

            if (current == (-1, -1)) break;

            visited[current.x, current.y] = true;

            foreach ((int dx, int dy) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) }) {
                int neighborX = current.x + dx;
                int neighborY = current.y + dy;
                bool isOutsideRegion = neighborX < 0 || neighborX >= width || neighborY < 0 || neighborY >= height;

                if (isOutsideRegion || visited[neighborX, neighborY] || !walkableTiles[neighborX, neighborY])
                    continue;

                int newDistance = distances[current.x, current.y] + 1;

                if (newDistance < distances[neighborX, neighborY])
                    distances[neighborX, neighborY] = newDistance;
            }
        }

        return distances;
    }
}