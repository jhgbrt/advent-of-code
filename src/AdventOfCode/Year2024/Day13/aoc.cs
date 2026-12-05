namespace AdventOfCode.Year2024.Day13;

public class AoC202413(Stream input)
{
    public AoC202413() : this(Read.InputStream()) {}
    readonly ImmutableArray<Machine> items = ReadInput(input).ToImmutableArray();

    private static IEnumerable<Machine> ReadInput(Stream stream)
    {
        using var sr = new StreamReader(stream);
        while (!sr.EndOfStream)
        {
            var buttonA = Regexes.Button().As<Delta>(sr.ReadLine()!);
            var buttonB = Regexes.Button().As<Delta>(sr.ReadLine()!);
            var prize = Regexes.Prize().As<Coordinate>(sr.ReadLine()!);
            yield return new Machine(buttonA, buttonB, prize);
            sr.ReadLine();
        }
    }

    public long Part1() => items.Select(m => m.Solve(Delta.Zero)).Sum();
    public long Part2() => items.Select(m => m.Solve(Delta.Square(10_000_000_000_000))).Sum();

}

readonly record struct Coordinate(long x, long y)
{
    public static Coordinate operator +(Coordinate left, Delta d) => new(left.x + d.dx, left.y + d.dy);
}
readonly record struct Delta(long dx, long dy)
{
    public readonly static Delta Zero = default;
    public static Delta Square(long value) => new(value, value);
}

readonly record struct Machine(Delta A, Delta B, Coordinate Prize)
{
    public long Solve(Delta delta)
    {
        var ((dxa, dya), (dxb, dyb), (x, y)) = (A, B, Prize + delta);

        // Solve the 2x2 system with Cramer's rule.
        // dxa*a + dxb*b = x
        // dya*a + dyb*b = y
        long det = dxa * dyb - dya * dxb;
        if (det == 0) return 0;

        long numA = x * dyb - y * dxb;
        long numB = y * dxa - x * dya;

        if (numA % det != 0 || numB % det != 0) return 0;

        long a = numA / det;
        long b = numB / det;

        if (a < 0 || b < 0) return 0;

        // Part 1 constraint: at most 100 presses of each button (delta=0 in Part1).
        if (delta == Delta.Zero && (a > 100 || b > 100)) return 0;

        return 3 * a + b;
    }
}

static partial class Regexes
{
    [GeneratedRegex(@"Button [AB]: X(?<dx>[+\-\d]+), Y(?<dy>[+\-\d]+)")]
    public static partial Regex Button();

    [GeneratedRegex(@"Prize: X=(?<x>[\d]+), Y=(?<y>[\d]+)")]
    public static partial Regex Prize();
}

public class AoC202413Tests
{
    private readonly AoC202413 sut;
    public AoC202413Tests()
    {
        var input = Read.SampleStream();
        sut = new AoC202413(input);
    }

    [Fact]
    public void TestParsing()
    {
    }

    [Fact]
    public void TestPart1()
    {
        Assert.Equal(480, sut.Part1());
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal(875318608908, sut.Part2());
    }
}

