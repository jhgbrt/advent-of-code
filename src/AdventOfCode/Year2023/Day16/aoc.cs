namespace AdventOfCode.Year2023.Day16;

public class AoC202316
{
    readonly string[] grid;
    readonly int width, height;
    readonly int[] seen;     // (tile, direction) -> id of the last start that visited it
    readonly int[] lit;      // tile -> id of the last start that energized it
    readonly Stack<Vector> stack = new();
    int run;
    public AoC202316() : this(Read.InputLines()) { }
    public AoC202316(string[] input)
    {
        (grid, width, height) = (input, input[0].Length, input.Length);
        seen = new int[width * height * 4];
        lit = new int[width * height];
    }

    public int Part1() => Calculate(new(new(-1, 0), Direction.E));

    public int Part2() => (
                from x in Range(0, width)
                from p in ((y: -1, d: Direction.S), (y: height, d: Direction.N)).AsEnumerable()
                select new Vector(new(x, p.y), p.d)
                ).Concat(
                from y in Range(0, height)
                from p in ((x: -1, d: Direction.E), (x: width, d: Direction.W)).AsEnumerable()
                select new Vector(new(p.x, y), p.d)
            ).Select(Calculate).Max();

    int Calculate(Vector start)
    {
        run++;
        var count = 0;
        stack.Push(start);
        while (stack.TryPop(out var v))
        {
            var (pos, d) = v;
            var next = d switch { Direction.N => pos.N, Direction.E => pos.E, Direction.S => pos.S, _ => pos.W };
            if (next.x < 0 || next.y < 0 || next.x >= width || next.y >= height) continue;
            var t = next.y * width + next.x;
            var s = t * 4 + (int)d;
            if (seen[s] == run) continue;
            seen[s] = run;
            if (lit[t] != run) { lit[t] = run; count++; }
            switch (grid[next.y][next.x], d)
            {
                case ('-', Direction.N or Direction.S):
                    stack.Push(new(next, Direction.E));
                    stack.Push(new(next, Direction.W));
                    break;
                case ('|', Direction.E or Direction.W):
                    stack.Push(new(next, Direction.N));
                    stack.Push(new(next, Direction.S));
                    break;
                case ('/', _):
                    stack.Push(new(next, d switch { Direction.N => Direction.E, Direction.E => Direction.N, Direction.S => Direction.W, _ => Direction.S }));
                    break;
                case ('\\', _):
                    stack.Push(new(next, d switch { Direction.N => Direction.W, Direction.W => Direction.N, Direction.E => Direction.S, _ => Direction.E }));
                    break;
                default:
                    stack.Push(new(next, d));
                    break;
            }
        }
        return count;
    }
}

public class AoC202316Tests
{
    readonly AoC202316 sut = new(Read.SampleLines());

    [Fact]
    public void TestPart1()
    {
        Assert.Equal(46, sut.Part1());
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal(51, sut.Part2());
    }
}

public enum Direction { N, E, S, W }

readonly record struct Coordinate(int x, int y)
{
    public override string ToString() => $"({x},{y})";
    public Coordinate N => new(x, y - 1);
    public Coordinate E => new(x + 1, y);
    public Coordinate S => new(x, y + 1);
    public Coordinate W => new(x - 1, y);
}

readonly record struct Vector(Coordinate pos, Direction d)
{
    public override string ToString() => $"{pos},{d}";
}
