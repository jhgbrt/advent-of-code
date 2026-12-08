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

    /*
        Step 11:

seed   abcde (5)

start  60
length  8

        0        1         2         3         4         5         6         7         8         9
pos     123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890

step         1234567890123456789012345
pos          1324321543216543217654321
        abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccd
                  ^^^^^^^^^^^                                       vvvvvvvvvvv
        abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccdceacbedeacc
    */


    public string Part1()
    {
        return Calculate(0);
    }

    private string Calculate(long offset)
    {
        var sb = new StringBuilder(length);
        for (var i = 0; i < length; i++)
        {
            var p = Start + offset - 1 + i;
            var s = p;
            while (s >= seed.Length)
            {
                // largest n such that 1 + 2 + ... + n <= s
                var n = (long)Floor((Sqrt(1 + 8 * (s - seed.Length)) - 1) / 2);
                var start = seed.Length + n * (n + 1) / 2;
                var k = s - start;
                s = 2 * n - k;

            }
            sb.Append(seed[(int)s]);
        }
        return sb.ToString();
    }

    public string Part2()
    {
        return Calculate(100000000000000);
    }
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
        Assert.Equal("edebcaac", sut.Part2());
    }
}
