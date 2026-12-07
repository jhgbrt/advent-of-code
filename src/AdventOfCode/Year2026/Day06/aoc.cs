namespace AdventOfCode.Year2026.Day06;
public class AoC202606(string[] input, TextWriter writer)
{
    public AoC202606():this(Read.InputLines(), Console.Out) {}
    internal ImmutableArray<Item> Items = [.. input.Select(Item.Parse)];

    public int Part1() => -1;
    public int Part2() => -1;
}

readonly record struct Item(int Id, ImmutableArray<int> Connections)
{
    public static Item Parse(string line)
    {
        var (id, rest) = line.Split('-') switch { [var a, var b] => (a, b), _ => throw new FormatException(line) };
        return new(int.Parse(id), [.. rest.Split(',').Select(int.Parse)]);
    }
}

public class AoC202606Tests
{
    private readonly AoC202606 sut;
    public AoC202606Tests(ITestOutputHelper output)
    {
        var input = Read.SampleLines();
        sut = new AoC202606(input, new TestWriter(output));
    }

    [Fact]
    public void TestParsing()
    {
        Assert.Equal(7, sut.Items.Length);
        Assert.Equal(7, sut.Items[0].Id);
        Assert.Equal(new[] { 8 }, sut.Items[0].Connections.ToArray());
        Assert.Equal(5, sut.Items[3].Id);
        Assert.Equal(new[] { 7, 6, 2 }, sut.Items[3].Connections.ToArray());
    }

    [Fact]
    public void TestPart1()
    {
        Assert.Equal(6, sut.Part1());
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal(-1, sut.Part2());
    }
}
