namespace AdventOfCode.Year2026.Day02;

public class AoC202602(string program, TextWriter writer)
{
    public AoC202602() : this(Read.InputText().Trim(), Console.Out) {}

    const string Markers = "roygbv";

    // Steps from one colour to the next marker of another; the same colour is a full lap (6).
    static int Distance(int from, int to) => (to - from + 5) % 6 + 1;

    public int Part1()
    {
        var (current, total) = (0, 0);
        foreach (var c in program)
        {
            var target = Markers.IndexOf(c);
            total += Distance(current, target);
            current = target;
        }
        return total;
    }

    public int Part2()
    {
        // Order doesn't matter once we may rearrange: only the count per colour does.
        Span<int> left = stackalloc int[6];
        foreach (var c in program) left[Markers.IndexOf(c)]++;

        var (current, total) = (0, 0);
        foreach (var c in program)
        {
            // Candidates from furthest to nearest: the current colour (6), then the one before it (5), ...
            var target = current;
            while (left[target] == 0) target = (target + 5) % 6;
            left[target]--;
            total += Distance(current, target);
            current = target;
        }
        return total;
    }
}

public class AoC202602Tests(ITestOutputHelper output)
{
    private readonly AoC202602 sut = new(Read.SampleText().Trim(), new TestWriter(output));

    [Fact]
    public void TestPart1()
    {
        Assert.Equal(16, sut.Part1());
    }

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void TestPart1Examples(string program, int expected)
    {
        Assert.Equal(expected, new AoC202602(program, new TestWriter(output)).Part1());
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void TestPart2(string program, int expected)
    {
        Assert.Equal(expected, new AoC202602(program, new TestWriter(output)).Part2());
    }
}
