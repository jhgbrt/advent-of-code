namespace AdventOfCode.Year2018.Day06;

public class AoC201806
{
    static string[] input = Read.InputLines();

    public object Part1() => Part1(input);
    public object Part2() => Part2(input);

    public static int Part1(string[] input)
    {
        var points = input.ToCoordinates().ToArray();
        int n = points.Length;

        int minX = int.MaxValue, minY = int.MaxValue;
        int maxX = int.MinValue, maxY = int.MinValue;
        for (int i = 0; i < n; i++)
        {
            var (x, y) = points[i];
            if (x < minX) minX = x;
            if (y < minY) minY = y;
            if (x > maxX) maxX = x;
            if (y > maxY) maxY = y;
        }

        var area = new int[n];
        var infinite = new bool[n];

        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                int bestDist = int.MaxValue;
                int bestIdx = -1;
                bool tie = false;

                for (int i = 0; i < n; i++)
                {
                    var p = points[i];
                    int d = Math.Abs(p.x - x) + Math.Abs(p.y - y);

                    if (d < bestDist)
                    {
                        bestDist = d;
                        bestIdx = i;
                        tie = false;
                    }
                    else if (d == bestDist)
                    {
                        tie = true;
                    }
                }

                if (!tie)
                {
                    area[bestIdx]++;
                    if (x == minX || x == maxX || y == minY || y == maxY)
                        infinite[bestIdx] = true;
                }
            }
        }

        int best = 0;
        for (int i = 0; i < n; i++)
        {
            if (!infinite[i] && area[i] > best) best = area[i];
        }

        return best;
    }

    public static int Part2(string[] input) => Part2(input, 10000);

    public static int Part2(string[] input, int max)
    {
        var points = input.ToCoordinates().ToArray();
        int n = points.Length;

        int minX = int.MaxValue, minY = int.MaxValue;
        int maxX = int.MinValue, maxY = int.MinValue;
        for (int i = 0; i < n; i++)
        {
            var (x, y) = points[i];
            if (x < minX) minX = x;
            if (y < minY) minY = y;
            if (x > maxX) maxX = x;
            if (y > maxY) maxY = y;
        }

        // Safe padding: beyond this, even the minimal possible sum grows past max.
        int pad = max / n;
        minX -= pad;
        minY -= pad;
        maxX += pad;
        maxY += pad;

        int count = 0;
        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                int sum = 0;
                for (int i = 0; i < n; i++)
                {
                    var p = points[i];
                    sum += Math.Abs(p.x - x) + Math.Abs(p.y - y);
                    if (sum >= max) break;
                }

                if (sum < max) count++;
            }
        }

        return count;
    }

}


static class Ex
{
    private static readonly Regex _regex = new Regex(@"(\d+), (\d+)", RegexOptions.Compiled);
    public static (int x, int y) ToCoordinate(this string input)
    {
        var match = _regex.Match(input);
        return (int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value));
    }

    public static IEnumerable<(int x, int y)> ToCoordinates(this IEnumerable<string> input) => input.Select(ToCoordinate);

}