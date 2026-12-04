namespace AdventOfCode.Year2023.Day23;

// Exhaustive DFS for the longest path over the junction graph, with pruning:
// - the goal hangs off a single junction; once there, going anywhere else cuts the goal off;
// - branch and bound: every remaining step leaves an unvisited junction over one of its edges, so the
//   rest of the path is at most the sum of the longest edge of each junction not yet left. If that
//   can't beat the best path so far, the branch is dropped.
public class AoC202323
{
    readonly string[] input;
    public AoC202323() : this(Read.InputLines()) { }
    public AoC202323(string[] input) => this.input = input;

    public int Part1() => Solve(new JunctionGraph(input, slippery: true));
    public int Part2() => Solve(new JunctionGraph(input, slippery: false));

    static int Solve(JunctionGraph g)
    {
        // the junction the goal hangs off (the goal is a dead end, so it has a single neighbour)
        var last = Enumerable.Range(0, g.Count).Single(i => g.To[i].Contains(g.Goal));
        var lastDistance = g.Distance[last][Array.IndexOf(g.To[last], g.Goal)];
        var longestEdge = g.Distance.Select(d => d.DefaultIfEmpty(0).Max()).ToArray();

        var best = int.MinValue;
        Walk(g.Start, 0UL, 0, longestEdge.Sum() - longestEdge[g.Goal]);
        return best;

        void Walk(int node, ulong visited, int length, int bound)
        {
            if (node == last)
            {
                best = Math.Max(best, length + lastDistance);
                return;
            }
            if (length + bound <= best) return;
            visited |= 1UL << node;
            bound -= longestEdge[node];
            var (to, distance) = (g.To[node], g.Distance[node]);
            for (int i = 0; i < to.Length; i++)
                if ((visited & (1UL << to[i])) == 0)
                    Walk(to[i], visited, length + distance[i], bound);
        }
    }
}

public class AoC202323Tests
{
    readonly AoC202323 sut = new(Read.SampleLines());

    [Fact]
    public void TestPart1()
    {
        Assert.Equal(94, sut.Part1());
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal(154, sut.Part2());
    }
}

// The junctions of the map with the corridors between them, as integer ids and arrays.
// Edges are found by walking each corridor out of each junction.
class JunctionGraph
{
    static readonly (int dx, int dy)[] Delta = [(0, -1), (1, 0), (0, 1), (-1, 0)]; // N E S W
    const string Slopes = "^>v<"; // the slope that only allows moving in direction d is Slopes[d]

    public readonly int Count, Start, Goal;
    public readonly int[][] To, Distance;

    public JunctionGraph(string[] grid, bool slippery)
    {
        var (width, height) = (grid[0].Length, grid.Length);
        bool Open(int x, int y) => x >= 0 && y >= 0 && x < width && y < height && grid[y][x] != '#';
        bool CanLeave(int x, int y, int d) => !slippery || grid[y][x] == '.' || grid[y][x] == Slopes[d];

        var ids = new Dictionary<(int x, int y), int>();
        var nodes = new List<(int x, int y)>();
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                if (Open(x, y) && Delta.Count(d => Open(x + d.dx, y + d.dy)) != 2)
                {
                    ids[(x, y)] = nodes.Count;
                    nodes.Add((x, y));
                }
        if (nodes.Count > 64) throw new NotSupportedException("more than 64 junctions");

        Count = nodes.Count;
        Start = ids[(grid[0].IndexOf('.'), 0)];
        Goal = ids[(grid[^1].IndexOf('.'), height - 1)];

        var edges = new Dictionary<int, int>[Count];
        for (int i = 0; i < Count; i++)
        {
            edges[i] = [];
            for (int d0 = 0; d0 < 4; d0++)
            {
                var (x, y) = nodes[i];
                if (!Open(x + Delta[d0].dx, y + Delta[d0].dy) || !CanLeave(x, y, d0)) continue;
                var (d, distance, ok) = (d0, 1, true);
                (x, y) = (x + Delta[d].dx, y + Delta[d].dy);
                while (ok && !ids.ContainsKey((x, y)))
                {
                    // a corridor tile has exactly one open neighbour besides the one we came from
                    d = Enumerable.Range(0, 4).First(e => e != (d + 2) % 4 && Open(x + Delta[e].dx, y + Delta[e].dy));
                    ok = CanLeave(x, y, d);
                    (x, y) = (x + Delta[d].dx, y + Delta[d].dy);
                    distance++;
                }
                if (!ok) continue;
                var j = ids[(x, y)];
                edges[i][j] = Math.Max(edges[i].GetValueOrDefault(j), distance);
            }
        }
        To = [.. edges.Select(e => e.Keys.ToArray())];
        Distance = [.. edges.Select(e => e.Values.ToArray())];
    }
}
