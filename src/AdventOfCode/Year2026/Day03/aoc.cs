namespace AdventOfCode.Year2026.Day03;
public class AoC202603(string[] input, TextWriter writer)
{
    public AoC202603() : this(Read.InputLines(), Console.Out) {}
    readonly FiniteGrid grid = new FiniteGrid(input);

    public int Part1()
    {
        writer.WriteLine(grid);

        return -1;
    }
    public int Part2() => -1;
}

public class AoC202603Tests(ITestOutputHelper output)
{
    private readonly AoC202603 sut = new(Read.SampleLines(), new TestWriter(output));

    [Fact]
    public void TestParsing()
    {
        var grid = new FiniteGrid(Read.SampleLines(6));
        Assert.Equal(7, grid.Width);
        Assert.Equal(7, grid.Height);
        Assert.Equal('#', grid[0, 0]);
        Assert.Equal('.', grid[1, 0]);
        Assert.Equal('#', grid[6, 2]);
    }

    [Fact]
    public void TestPart1()
    {
        Assert.Equal(1, sut.Part1());
    }

    [Theory]
    [InlineData(null, 1)]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 1)]
    [InlineData(4, 2)]
    [InlineData(5, 2)]
    [InlineData(6, 2)]
    [InlineData(7, 2)]
    [InlineData(8, 5)]
    [InlineData(9, 30)]
    public void TestPart1Examples(int? sample, int expected)
    {
        Assert.Equal(expected, new AoC202603(Read.SampleLines(sample), new TestWriter(output)).Part1());
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal(-1, sut.Part2());
    }
}
