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
    public int Part2() => -1;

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
    public void TestPart1()
    {
        Assert.Equal(6, sut.Part1());
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal(-1, sut.Part2());
    }
}
