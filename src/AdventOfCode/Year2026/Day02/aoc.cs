namespace AdventOfCode.Year2026.Day02;


public class AoC202602(string program, TextWriter writer)
{
    public AoC202602() : this(Read.InputText().Trim(), Console.Out) {}

    const string markers = "roygbv";

    public int Part1()
    {
        int current = 0, total = 0;
        foreach (var c in program)
        {
            var target = markers.IndexOf(c);
            total += (target - current + 5) % 6 + 1;
            current = target;
        }
        return total;
    }


    // roygbv roygbv roygbvroygbvroygbvroygbv

    // groovyyoyo
    // --> 

    // when on 'r', the the furthest away i 'r' then v then b then g then y then o
    // when on 'o', the furthest away is 'o' then 'y' then 'g' then 'b' then 'v' then 'r'


    public int Part2() 
    {
        var array = program.ToList();

        int current = 0, total = 0;

        while (array.Any())
        {
            // find the furthest away color from current
            var c = array.OrderByDescending(c => (markers.IndexOf(c) - current + 5) % 6 + 1).First();
            array.Remove(c);
            var target = markers.IndexOf(c);
            total += (target - current + 5) % 6 + 1;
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
