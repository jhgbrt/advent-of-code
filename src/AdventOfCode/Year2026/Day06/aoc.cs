namespace AdventOfCode.Year2026.Day06;
public class AoC202606(string[] input, TextWriter writer)
{
    public AoC202606():this(Read.InputLines(), Console.Out) {}
    internal ImmutableArray<Item> Items = [.. input.Select(Item.Parse)];
    internal Dictionary<int, HashSet<int>> Neighbours => field ??= BuildNeighbours(Items);

    // The middle light is the one with exactly 4 lights tied at its largest distance (the corners).
    public int Part1()
    {
        foreach (var n in Neighbours.Keys)
        {
            var maxdistance = 0;
            var counter = 0;
            foreach (var (m, distance) in Distances(n))
            {
                if (m == n) continue;
                if (distance > maxdistance)
                {
                    maxdistance = distance;
                    counter = 1;
                }
                else if (distance == maxdistance)
                {
                    counter++;
                }
            }
            if (counter == 4)
                return n;
        }
        return -1;
    }
    public string Part2() => Part2(new(47, 30), new(29, 59), new(56, 35), 2026);

    // Place lights 1, 2 and 3 at the given coordinates; return the coordinates of target as "x,y".
    internal string Part2(Coordinate one, Coordinate two, Coordinate three, int target)
    {
        var pos = Coordinates();
        foreach (var t in Orientations)
        {
            var (sx, sy) = t(pos[1]);
            var shift = (dx: one.x - sx, dy: one.y - sy);
            Coordinate Place(int light) { var (x, y) = t(pos[light]); return new(x + shift.dx, y + shift.dy); }

            if (Place(2) == two && Place(3) == three)
            {
                var p = Place(target);
                return $"{p.x},{p.y}";
            }
        }
        return "-1";
    }

    // The 8 orientations of a square grid around (0,0): 4 rotations, each with or without a mirror.
    static readonly Func<Coordinate, (int x, int y)>[] Orientations =
    [
        p => (p.x, p.y),   p => (-p.x, p.y),
        p => (-p.y, p.x),  p => (p.y, p.x),
        p => (-p.x, -p.y), p => (p.x, -p.y),
        p => (p.y, -p.x),  p => (-p.y, -p.x),
    ];

    // Coordinates for every light, with the middle light at (0,0), in an arbitrary rotation/flip.
    internal Dictionary<int, Coordinate> Coordinates()
    {
        var center = Part1();
        var dist = Distances(center);
        var pos = new Dictionary<int, Coordinate> { [center] = new(0, 0) };

        // Ring 1: the two free choices.
        var ring1 = Neighbours[center].ToList();
        var a = ring1[0];
        pos[a] = new(-1, 0);
        foreach (var b in ring1.Skip(1))
        {
            if (Common(a, b).SequenceEqual([center]))
                pos[b] = new(1, 0);
            else if (!pos.ContainsValue(new(0, 1)))
                pos[b] = new(0, 1);
            else
                pos[b] = new(0, -1);
        }

        // Rings 2, 3, ...: everything else is forced.
        foreach (var x in dist.Where(kv => kv.Value >= 2).OrderBy(kv => kv.Value).Select(kv => kv.Key))
        {
            var d = dist[x];
            var inner = Neighbours[x].Where(n => dist[n] == d - 1).ToList();
            if (inner is [var p, var q])
            {
                var r = Common(p, q).Single(n => dist[n] == d - 2);
                pos[x] = new(pos[p].x + pos[q].x - pos[r].x, pos[p].y + pos[q].y - pos[r].y);
            }
            else
            {
                var s = inner.Single();
                var r = Neighbours[s].Single(n => dist[n] == d - 2);
                pos[x] = new(2 * pos[s].x - pos[r].x, 2 * pos[s].y - pos[r].y);
            }
        }
        return pos;

        IEnumerable<int> Common(int u, int v) => Neighbours[u].Intersect(Neighbours[v]);
    }

    // Wires are undirected: every connection is added in both directions.
    static Dictionary<int, HashSet<int>> BuildNeighbours(IEnumerable<Item> items)
    {
        var neighbours = new Dictionary<int, HashSet<int>>();
        foreach (var item in items)
            foreach (var other in item.Connections)
            {
                Add(item.Id, other);
                Add(other, item.Id);
            }
        return neighbours;

        void Add(int from, int to)
        {
            if (!neighbours.TryGetValue(from, out var set))
                neighbours[from] = set = [];
            set.Add(to);
        }
    }

    // Number of wires (hops) from start to every reachable light.
    internal Dictionary<int, int> Distances(int start)
    {
        var distances = new Dictionary<int, int> { [start] = 0 };
        var queue = new Queue<int>();
        queue.Enqueue(start);
        while (queue.TryDequeue(out var current))
        {
            var next = distances[current] + 1;
            foreach (var n in Neighbours[current])
                if (distances.TryAdd(n, next))
                    queue.Enqueue(n);
        }
        return distances;
    }
}

readonly record struct Item(int Id, ImmutableArray<int> Connections)
{
    public static Item Parse(string line)
    {
        var (id, rest) = line.Split('-') switch { [var a, var b] => (a, b), _ => throw new FormatException(line) };
        return new(int.Parse(id), [.. rest.Split(',').Select(int.Parse)]);
    }
}

public class AoC202606Tests
{
    private readonly AoC202606 sut;
    public AoC202606Tests(ITestOutputHelper output)
    {
        var input = Read.SampleLines();
        sut = new AoC202606(input, new TestWriter(output));
    }

    [Fact]
    public void TestParsing()
    {
        Assert.Equal(7, sut.Items.Length);
        Assert.Equal(7, sut.Items[0].Id);
        Assert.Equal(new[] { 8 }, sut.Items[0].Connections.ToArray());
        Assert.Equal(5, sut.Items[3].Id);
        Assert.Equal(new[] { 7, 6, 2 }, sut.Items[3].Connections.ToArray());
    }

    [Fact]
    public void TestNeighbours()
    {
        Assert.Equal(9, sut.Neighbours.Count);
        Assert.Equal(new[] { 1, 5, 8, 9 }, sut.Neighbours[6].Order());
        Assert.Equal(new[] { 1, 9 }, sut.Neighbours[4].Order());
    }

    [Theory]
    [InlineData(4, 4, 0)]
    [InlineData(4, 9, 1)]
    [InlineData(4, 6, 2)]
    [InlineData(4, 7, 4)]
    [InlineData(6, 3, 2)]
    public void TestDistances(int from, int to, int expected)
    {
        var distances = sut.Distances(from);
        Assert.Equal(9, distances.Count);
        Assert.Equal(expected, distances[to]);
    }

    [Fact]
    public void TestCoordinates()
    {
        var pos = sut.Coordinates();
        Assert.Equal(9, pos.Count);
        Assert.Equal(9, pos.Values.Distinct().Count());
        Assert.Equal(new Coordinate(0, 0), pos[6]);
        // every wire joins two lights one step apart
        foreach (var (light, neighbours) in sut.Neighbours)
            foreach (var n in neighbours)
                Assert.Equal(1, pos[light].ManhattanDistance(pos[n]));
        // the corners of the sample grid end up diagonal to the middle
        foreach (var corner in new[] { 4, 2, 3, 7 })
            Assert.True(Math.Abs(pos[corner].x) == 1 && Math.Abs(pos[corner].y) == 1);
    }

    [Fact]
    public void TestPart1()
    {
        Assert.Equal(6, sut.Part1());
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal("12,22", sut.Part2(new(11, 20), new(10, 22), new(12, 20), 7));
    }
}
