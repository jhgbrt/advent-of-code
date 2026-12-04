namespace AdventOfCode.Year2026.Day01;

public class AoC202601(int[] input, TextWriter writer)
{
    public AoC202601() : this(Read.InputLines().Select(int.Parse).ToArray(), Console.Out) {}

    public int Part1()
    {
        var q = from x in input
                group x by x into g
                let Count = g.Count()
                orderby Count descending
                select g.Key;

        return q.Take(3).Product();
    }
    public int Part2() 
    {
        var q = from x in input
                group x by x into g
                let Count = g.Count()
                orderby Count 
                select g.Key;
        return q.Take(3).Product();
    }
}

public class AoC202601Tests
{
    private readonly AoC202601 sut;
    public AoC202601Tests(ITestOutputHelper output)
    {
        var input = Read.SampleLines();
        sut = new AoC202601(input.Select(int.Parse).ToArray(), new TestWriter(output));
    }

    [Fact]
    public void TestParsing()
    {
    }

    [Fact]
    public void TestPart1()
    {
        Assert.Equal(186276, sut.Part1());
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal(193050, sut.Part2());
    }
}