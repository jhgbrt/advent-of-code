namespace AdventOfCode.Year2026.Day02;

public class AoC202602(string[] input, TextWriter writer)
{
    public AoC202602() : this(Read.InputLines(), Console.Out) {}

    public int Part1()
    {

        return -1;
    }
    public int Part2() => -1;
}

public class AoC202602Tests
{
    private readonly AoC202602 sut;
    public AoC202602Tests(ITestOutputHelper output)
    {
        var input = Read.SampleLines();
        sut = new AoC202602(input, new TestWriter(output));
    }

    [Fact]
    public void TestParsing()
    {
    }

    [Fact]
    public void TestPart1()
    {
        Assert.Equal(-1, sut.Part1());
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal(-1, sut.Part2());
    }
}