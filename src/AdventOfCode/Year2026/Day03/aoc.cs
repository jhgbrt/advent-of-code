namespace AdventOfCode.Year2026.Day03;
public class AoC202603(string[] input, TextWriter writer)
{
    public AoC202603() : this(Read.InputLines(), Console.Out) {}
    readonly FiniteGrid grid = new FiniteGrid(input);

    public int Part1()
    {
        // From each tree (a, b), look only right and down: each square is found from its top-left corner.
        var count = 0;
        for (var b = 0; b < grid.Height; b++)
        for (var a = 0; a < grid.Width; a++)
        {
            if (grid[a, b] != '#') continue;
            for (var d = 1; a + d < grid.Width && b + d < grid.Height; d++)
            {
                if (grid[a + d, b] == '#' && grid[a, b + d] == '#' && grid[a + d, b + d] == '#')
                    count++;
            }
        }
        return count;
    }
    public int Part2()
    {
        // From each tree (a, b), take a side (dx, dy) with dx >= 1, dy >= 0, and turn it by (-dy, +dx).
        var count = 0;
        for (var b = 0; b < grid.Height; b++)
        for (var a = 0; a < grid.Width; a++)
        {
            if (grid[a, b] != '#') continue;
            for (var dx = 1; a + dx < grid.Width; dx++)
            for (var dy = 0; b + dy < grid.Height; dy++)
            {
                if (grid[a + dx, b + dy] == '#'
                    && grid[a + dx - dy, b + dx + dy] == '#'
                    && grid[a - dy, b + dx] == '#')
                    count++;
            }
        }
        return count;
    }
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
        Assert.Equal(1, sut.Part2());
    }

    [Theory]
    [InlineData(null, 1)]
    [InlineData(10, 1)]
    [InlineData(11, 1)]
    [InlineData(12, 1)]
    [InlineData(13, 6)]
    [InlineData(14, 6)]
    [InlineData(3, 5)]
    [InlineData(15, 196)]
    public void TestPart2Examples(int? sample, int expected)
    {
        Assert.Equal(expected, new AoC202603(Read.SampleLines(sample), new TestWriter(output)).Part2());
    }
}
