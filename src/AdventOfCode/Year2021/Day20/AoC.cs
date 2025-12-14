using static System.Math;
namespace AdventOfCode.Year2021.Day20;

public class AoC202120
{
    static string[] input = Read.InputLines();
    static string algorithm = input[0];
    static Grid grid = CreateGrid(input.Skip(2));
    public object Part1() => grid.Enhance(algorithm, 2);
    public object Part2() => grid.Enhance(algorithm, 50);


    internal static Grid CreateGrid(IEnumerable<string> input)
        => new Grid((from line in input.Select((s, y) => (s, y))
                     from c in line.s.Select((c, x) => (c, x))
                     where c.c == '#'
                     select new Coordinate(c.x, line.y)).ToHashSet()
                );
}

readonly record struct Coordinate(int x, int y);

class Grid
{
    private readonly HashSet<Coordinate> litPixels;
    private readonly (Coordinate min, Coordinate max) bounds;

    public Grid(HashSet<Coordinate> litPixels)
    {
        this.litPixels = litPixels;
        if (litPixels.Count > 0)
        {
            int minX = int.MaxValue, minY = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue;
            foreach (var p in litPixels)
            {
                if (p.x < minX) minX = p.x;
                if (p.y < minY) minY = p.y;
                if (p.x > maxX) maxX = p.x;
                if (p.y > maxY) maxY = p.y;
            }
            bounds = (new(minX, minY), new(maxX, maxY));
        }
    }

    public int Enhance(string algorithm, int iterations)
    {
        var current = litPixels;
        var (minX, minY) = bounds.min;
        var (maxX, maxY) = bounds.max;
        bool infiniteIsLit = false;

        for (int iter = 0; iter < iterations; iter++)
        {
            var next = new HashSet<Coordinate>();
            
            // Expand bounds for next iteration
            int newMinX = minX - 1;
            int newMinY = minY - 1;
            int newMaxX = maxX + 1;
            int newMaxY = maxY + 1;

            for (int y = newMinY; y <= newMaxY; y++)
            {
                for (int x = newMinX; x <= newMaxX; x++)
                {
                    int index = 0;
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            var coord = new Coordinate(x + dx, y + dy);
                            bool isLit;
                            
                            // Check if coordinate is in current bounds
                            if (coord.x < minX || coord.x > maxX || coord.y < minY || coord.y > maxY)
                                isLit = infiniteIsLit;
                            else
                                isLit = current.Contains(coord);
                            
                            index = (index << 1) | (isLit ? 1 : 0);
                        }
                    }

                    if (algorithm[index] == '#')
                        next.Add(new Coordinate(x, y));
                }
            }

            current = next;
            minX = newMinX;
            minY = newMinY;
            maxX = newMaxX;
            maxY = newMaxY;
            infiniteIsLit = infiniteIsLit ? algorithm[511] == '#' : algorithm[0] == '#';
        }

        return current.Count;
    }
}
