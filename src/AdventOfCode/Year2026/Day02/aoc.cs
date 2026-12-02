namespace AdventOfCode.Year2026.Day02;


// position: 0  1  2  3  4  5  6  7  8  9  10 11 12 ...
// colour:   r  o  y  g  b  v  r  o  y  g   b  v  r ...

// program: obbvb

//          position color instruction delta steps nextPos
//                 0     r           o     1     1       1
//                 1     o           b     3     4       4
//                 4     b           b     0     4       4


public class AoC202602(string program, TextWriter writer)
{
    public AoC202602() : this(Read.InputText().Trim(), Console.Out) {}

    const string markers = "roygbv";

    public int Part1()
    {
        var (position, color) = (0, 'r');
        var totalsteps = 0;
        foreach (var instruction in program)
        {
            var delta = markers.IndexOf(instruction) - markers.IndexOf(color);
            if (delta < 0) delta += markers.Length;
            var steps = color == instruction ? 6 : delta;
            position = (position + steps) % markers.Length;
            color = markers[position];
            totalsteps += steps;
        }

        return totalsteps;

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
