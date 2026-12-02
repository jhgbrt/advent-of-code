namespace AdventOfCode.Year2026.Day01;

public class AoC202601(string[] input, TextWriter writer)
{
    public AoC202601() : this(Read.InputLines(), Console.Out) {}

    public int Part1()
    {

        return -1;
    }
    public int Part2() => -1;
}

public class AoC202601Tests
{
    private readonly AoC202601 sut;
    public AoC202601Tests(ITestOutputHelper output)
    {
        var input = Read.SampleLines();
        sut = new AoC202601(input, new TestWriter(output));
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