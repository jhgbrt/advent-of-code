namespace AdventOfCode.Year2022.Day23;
using static Direction;


public class AoC202223
{
    static bool usesample = false;
    static string[] sample = Read.SampleLines();
    static string[] input = Read.InputLines();
    static string[] theinput = usesample ? sample : input;
    public object Part1() => Grid.Parse(theinput).DoMoves(10).CountEmptyInBounds();
    public object Part2() => Grid.Parse(theinput).DoMovesWhileMoving();
}


class Grid
{
    static readonly Direction[] Directions = [N, S, W, E];

    readonly HashSet<Coordinate> _items;
    readonly int _dirOffset;

    Grid(HashSet<Coordinate> items, int dirOffset)
    {
        _items = items;
        _dirOffset = dirOffset;
    }

    public static Grid Parse(string[] input)
    {
        var items = new HashSet<Coordinate>();
        for (int row = 0; row < input.Length; row++)
        {
            int y = input.Length - row - 1;
            var line = input[row];
            for (int x = 0; x < line.Length; x++)
            {
                if (line[x] == '#') items.Add(new Coordinate(x, y));
            }
        }

        return new Grid(items, 0);
    }

    public Grid DoMoves(int n)
    {
        var grid = this;
        for (int i = 0; i < n; i++)
            grid = grid.DoMove(out _);
        return grid;
    }

    public int DoMovesWhileMoving()
    {
        int round = 0;
        var grid = this;
        while (true)
        {
            grid = grid.DoMove(out var moved);
            round++;
            if (!moved) return round;
        }
    }

    public int CountEmptyInBounds()
    {
        int minX = int.MaxValue, minY = int.MaxValue;
        int maxX = int.MinValue, maxY = int.MinValue;

        foreach (var p in _items)
        {
            if (p.x < minX) minX = p.x;
            if (p.y < minY) minY = p.y;
            if (p.x > maxX) maxX = p.x;
            if (p.y > maxY) maxY = p.y;
        }

        int area = (maxX - minX + 1) * (maxY - minY + 1);
        return area - _items.Count;
    }

    Grid DoMove(out bool moved)
    {
        var proposals = new Dictionary<Coordinate, Coordinate>(_items.Count);
        var counts = new Dictionary<Coordinate, int>(_items.Count);

        foreach (var c in _items)
        {
            Coordinate proposed;

            if (!HasAnyNeighbour(c))
            {
                proposed = c;
            }
            else
            {
                proposed = c;
                for (int i = 0; i < 4; i++)
                {
                    var d = Directions[(_dirOffset + i) & 3];
                    if (CanMove(c, d))
                    {
                        proposed = c.Move(d);
                        break;
                    }
                }
            }

            proposals[c] = proposed;
            counts.TryGetValue(proposed, out var n);
            counts[proposed] = n + 1;
        }

        var next = new HashSet<Coordinate>(_items.Count);
        moved = false;

        foreach (var c in _items)
        {
            var proposed = proposals[c];
            if (counts[proposed] == 1)
            {
                next.Add(proposed);
                moved |= proposed != c;
            }
            else
            {
                next.Add(c);
            }
        }

        return new Grid(next, (_dirOffset + 1) & 3);
    }

    bool HasAnyNeighbour(Coordinate c)
        => _items.Contains(c.N()) || _items.Contains(c.NE()) || _items.Contains(c.E()) || _items.Contains(c.SE())
        || _items.Contains(c.S()) || _items.Contains(c.SW()) || _items.Contains(c.W()) || _items.Contains(c.NW());

    bool CanMove(Coordinate c, Direction d) => d switch
    {
        N => !_items.Contains(c.N()) && !_items.Contains(c.NE()) && !_items.Contains(c.NW()),
        E => !_items.Contains(c.E()) && !_items.Contains(c.NE()) && !_items.Contains(c.SE()),
        S => !_items.Contains(c.S()) && !_items.Contains(c.SE()) && !_items.Contains(c.SW()),
        W => !_items.Contains(c.W()) && !_items.Contains(c.NW()) && !_items.Contains(c.SW()),
        _ => false
    };
}

readonly record struct Coordinate(int x, int y)
{
    public override string ToString() => $"({x},{y})";
    public Coordinate Move(Direction d) => d switch
    {
        Direction.N => N(),
        Direction.E => E(),
        Direction.S => S(),
        Direction.W => W()
    };

    public IEnumerable<Coordinate> AllNeighbours()
    {
        yield return N();
        yield return NE();
        yield return E();
        yield return SE();
        yield return S();
        yield return SW();
        yield return W();
        yield return NW();
    }

    public Coordinate N() => this with { y = y + 1 };
    public Coordinate S() => this with { y = y - 1 };
    public Coordinate E() => this with { x = x + 1 };
    public Coordinate W() => this with { x = x - 1 };
    public Coordinate SE() => this with { x = x + 1, y = y - 1 };
    public Coordinate SW() => this with { x = x - 1,  y = y - 1 };
    public Coordinate NE() => this with { x = x + 1, y = y + 1 };
    public Coordinate NW() => this with { x = x - 1, y = y + 1 };
    public static readonly Coordinate MaxValue = new(int.MaxValue, int.MaxValue);
    public static readonly Coordinate MinValue = new(int.MinValue, int.MinValue);
}
enum Direction { N, E, S, W }

