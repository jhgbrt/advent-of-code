namespace AdventOfCode.Year2026.Day02;

public class AoC202602(string program, TextWriter writer)
{
    public AoC202602() : this(Read.InputText().Trim(), Console.Out) {}

    public int Part1()
    {

        return -1;
    }
    public int Part2() => -1;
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

    [Fact]
    public void TestPart2()
    {
        Assert.Equal(-1, sut.Part2());
    }
}
