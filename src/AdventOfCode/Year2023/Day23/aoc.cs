
namespace AdventOfCode.Year2023.Day23;
public class AoC202323
{
    public AoC202323():this(Read.InputLines(), Console.Out) {}
    readonly TextWriter writer;
    readonly Grid grid;
    readonly string[] input;
    public AoC202323(string[] input, TextWriter writer)
    {
        this.input = input;
        grid = new Grid(input);
        this.writer = writer;
    }

    public object Part1() => Solve(grid);
    public object Part2() => Solve(grid.With(b =>
    {
        var toclear = b.Where(kv => kv.Value is '>' or '<' or '^' or 'v').Select(kv => kv.Key).ToList();
        foreach (var item in toclear)
        {
            b.Remove(item);
        }
    }));

    int Solve(Grid grid)
    {
    
        var graph = ToGraph(grid);
        var (start, goal) = (
            grid[null, 0].Where(x => x.value == '.').Select(x => x.c).Single(), 
            grid[null, ^1].Where(x => x.value == '.').Select(x => x.c).Single()
            );

        var edgesbysource = graph.Edges.ToLookup(x => x.from);
        
        // Create a node index mapping for bit manipulation
        var nodeList = graph.Nodes.ToList();
        var nodeIndex = nodeList.Select((n, i) => (n, i)).ToDictionary(x => x.n, x => x.i);
        var startIdx = nodeIndex[start];
        var goalIdx = nodeIndex[goal];

        return LongestPathIterative(startIdx, goalIdx, nodeIndex, edgesbysource, nodeList.Count);
    }

    int LongestPathIterative(int startIdx, int goalIdx, Dictionary<Coordinate, int> nodeIndex, 
        ILookup<Coordinate, Edge<Coordinate>> graph, int nodeCount)
    {
        var stack = new Stack<(int nodeIdx, long visitedMask, int distance)>();
        var nodeList = nodeIndex.ToDictionary(kv => kv.Value, kv => kv.Key);
        stack.Push((startIdx, 1L << startIdx, 0));
        
        int maxDistance = 0;

        while (stack.Count > 0)
        {
            var (nodeIdx, visitedMask, distance) = stack.Pop();
            var node = nodeList[nodeIdx];

            if (nodeIdx == goalIdx)
            {
                maxDistance = Math.Max(maxDistance, distance);
                continue;
            }

            foreach (var edge in graph[node])
            {
                var toIdx = nodeIndex[edge.to];
                var toBit = 1L << toIdx;
                
                if ((visitedMask & toBit) == 0)
                {
                    stack.Push((toIdx, visitedMask | toBit, distance + edge.distance));
                }
            }
        }

        return maxDistance;
    }

    Graph<Coordinate> ToGraph(Grid map)
    {
        var nodes = (
            from pos in map.Points()
            orderby pos.y, pos.x
            where map[pos] != '#' && map.Neighbours(pos).Count(d => map[d] != '#') is not 2
            select pos
        ).ToHashSet();

        var edges = new List<Edge<Coordinate>>();

        // For each node, explore its neighbors to find connected nodes
        foreach (var node in nodes)
        {
            var visited = new HashSet<Coordinate> { node };
            var queue = new Queue<(Coordinate pos, int distance)>();
            
            // Get initial neighbors
            var initialNeighbours = map[node] switch
            {
                '>' => [node with { x = node.x + 1 }],
                '<' => [node with { x = node.x - 1 }],
                '^' => [node with { y = node.y - 1 }],
                'v' => [node with { y = node.y + 1 }],
                '.' => map.Neighbours(node).Where(p => map[p] != '#'),
                _ => []
            };

            foreach (var n in initialNeighbours)
            {
                if (map[n] != '#')
                    queue.Enqueue((n, 1));
            }

            while (queue.Count > 0)
            {
                var (pos, dist) = queue.Dequeue();
                
                if (!visited.Add(pos)) continue;

                // If we found another node, add the edge
                if (nodes.Contains(pos))
                {
                    edges.Add(new Edge<Coordinate>(node, pos, dist));
                    continue;
                }

                // Otherwise, keep exploring (this is a corridor)
                var neighbours = map[pos] switch
                {
                    '>' => [pos with { x = pos.x + 1 }],
                    '<' => [pos with { x = pos.x - 1 }],
                    '^' => [pos with { y = pos.y - 1 }],
                    'v' => [pos with { y = pos.y + 1 }],
                    '.' => map.Neighbours(pos).Where(p => map[p] != '#'),
                    _ => []
                };

                foreach (var n in neighbours)
                {
                    if (!visited.Contains(n) && map[n] != '#')
                    {
                        queue.Enqueue((n, dist + 1));
                    }
                }
            }
        }

        return new(edges.ToImmutableArray());
    }

}

public class AoC202323Tests
{
    private readonly AoC202323 sut;
    private TestWriter writer;
    public AoC202323Tests(ITestOutputHelper output)
    {
        var input = Read.SampleLines();
        writer = new TestWriter(output);
        sut = new AoC202323(input, writer);
    }

    [Fact]
    public void TestParsing()
    {
    }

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

class Grid
{

    readonly ImmutableDictionary<Coordinate, char> items;
    readonly Coordinate origin = new(0, 0);
    readonly Coordinate endmarker;
    readonly char empty;
    public int Height => endmarker.y;
    public int Width => endmarker.x;
    public Grid(string[] input, char empty = '.')
    : this(ToDictionary(input, empty), empty, new(input[0].Length, input.Length))
    {
    }
    static ImmutableDictionary<Coordinate, char> ToDictionary(string[] input, char empty)
    => (from y in Range(0, input.Length)
        from x in Range(0, input[y].Length)
        where input[y][x] != empty
        select (x, y, c: input[y][x])).ToImmutableDictionary(t => new Coordinate(t.x, t.y), t => t.c);

    internal Grid(ImmutableDictionary<Coordinate, char> items, char empty, Coordinate endmarker)
    {
        this.items = items;
        this.empty = empty;
        this.endmarker = endmarker;
    }

    public char this[Coordinate p] => items.TryGetValue(p, out var c) ? c : empty;
    public char this[(int x, int y) p] => this[new Coordinate(p.x, p.y)];
    public char this[int x, int y] => this[new Coordinate(x, y)];

    public IEnumerable<Coordinate> Points() =>
        from y in Range(origin.y, endmarker.y)
        from x in Range(origin.x, endmarker.x)
        select new Coordinate(x, y);

  
    public IEnumerable<(Coordinate c, char value)> this[Index? x, Index? y]
    {
        get
        {
            if (x.HasValue && y.HasValue)
            {
                var c = x.Value.IsFromEnd ? Width - x.Value.Value : x.Value.Value;
                var r = y.Value.IsFromEnd ? Height - y.Value.Value : y.Value.Value;
                yield return (new(r,c), this[(c, r)]);
            }
            else if (x.HasValue)
            {
                var c = x.Value.IsFromEnd ? Width - x.Value.Value : x.Value.Value;
                foreach (var r in Range(0, Height))
                    yield return (new(c, r), this[c, r]);
            }
            else if (y.HasValue)
            {
                var r = y.Value.IsFromEnd ? Height - y.Value.Value : y.Value.Value;
                foreach (var c in Range(0, Width))
                    yield return (new(c, r), this[c, r]);
            }
            else
            {
                foreach (var r in Range(0, Height))
                    foreach (var c in Range(0, Width))
                        yield return (new(c, r), this[c, r]);
            }
        }
    }

    public IEnumerable<Coordinate> Neighbours(Coordinate p)
        => from d in new[]
            {
                (-1, 0),
                (0, 1),
                (1, 0),
                (0, -1)
            }
           let n = p + d
           where IsValid(p + d)
           select p + d;
    public Grid With(Action<ImmutableDictionary<Coordinate, char>.Builder> action)
    {
        var builder = items.ToBuilder();
        action(builder);
        return new Grid(builder.ToImmutable(), empty, endmarker);
    }

    bool IsValid(Coordinate p) => p.x >= 0 && p.y >= 0 && p.x < endmarker.x && p.y < endmarker.y;

    public override string ToString()
    {
        var sb = new StringBuilder();
        for (int y = origin.y; y < endmarker.y; y++)
        {
            for (int x = origin.x; x < endmarker.x; x++) sb.Append(this[x, y]);
            sb.AppendLine();
        }
        return sb.ToString();
    }

}


readonly record struct Coordinate(int x, int y)
{
    public static Coordinate operator +(Coordinate left, (int dx, int dy) p) => new(left.x + p.dx, left.y + p.dy);
}
readonly record struct Edge(Coordinate start, Coordinate end, int distance);
readonly record struct Edge<TNode>(TNode from, TNode to, int distance);


class Graph<TNode>
{
    private IReadOnlySet<TNode> _nodes;
    private ImmutableArray<Edge<TNode>> _edges;
    public Graph(IEnumerable<Edge<TNode>> edges)
    {
        _nodes = edges.Select(e => e.from).Concat(edges.Select(e => e.to)).ToImmutableHashSet();
        _edges = edges.ToImmutableArray();
    }
    public IEnumerable<Edge<TNode>> Edges => _edges;
    public IReadOnlySet<TNode> Nodes => _nodes;
    
}