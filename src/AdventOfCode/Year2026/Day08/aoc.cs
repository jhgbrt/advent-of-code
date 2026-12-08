namespace AdventOfCode.Year2026.Day08;

public class AoC202608(string seed, int start, int length, TextWriter writer)
{
    public AoC202608() : this(Read.InputLines(), Console.Out) {}
    public AoC202608(string[] input, TextWriter writer) : this(
        input[0].Split(": ")[1],
        int.Parse(input[1].Split(": ")[1]),
        int.Parse(input[2].Split(": ")[1]),
        writer) {}

    internal string Seed => seed;
    internal int Start => start;
    internal int Length => length;

    public string Part1()
    {

        return "";
    }
    public int Part2() => -1;
}

public class AoC202608Tests
{
    private readonly AoC202608 sut;
    public AoC202608Tests(ITestOutputHelper output)
    {
        var input = Read.SampleLines();
        sut = new AoC202608(input, new TestWriter(output));
    }

    [Fact]
    public void TestParsing()
    {
        Assert.Equal("abcde", sut.Seed);
        Assert.Equal(60, sut.Start);
        Assert.Equal(8, sut.Length);
    }

    [Fact]
    public void TestPart1()
    {
        Assert.Equal("dceacbed", sut.Part1());
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal(-1, sut.Part2());
    }
}
