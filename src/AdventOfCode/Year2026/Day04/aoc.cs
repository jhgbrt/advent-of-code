namespace AdventOfCode.Year2026.Day04;

public class AoC202604(string[] input, TextWriter writer)
{
    public AoC202604() : this(Read.InputLines(), Console.Out) {}

    public int Part1() => input.Sum(MinimumLength);

    static int MinimumLength(string barcode)
    {
        outer: for (var length = 1; length < barcode.Length; length++)
        {
            // The first letter seen in each slot; '\0' means none yet.
            Span<char> slots = stackalloc char[length];
            slots.Clear();
            for (var n = 0; n < barcode.Length; n++)
            {
                var c = barcode[n];
                if (c == '?') continue;
                ref var slot = ref slots[n % length];
                if (slot == '\0') slot = c;
                else if (slot != c) continue outer; // conflict: try the next length
            }
            return length; // no conflict: the first length that works is the smallest
        }
        return barcode.Length;
    }
    public int Part2() => -1;
}

public class AoC202604Tests
{
    private readonly AoC202604 sut;
    public AoC202604Tests(ITestOutputHelper output)
    {
        var input = Read.SampleLines();
        sut = new AoC202604(input, new TestWriter(output));
    }

    [Fact]
    public void TestParsing()
    {
        var input = Read.SampleLines();
        Assert.Equal(6, input.Length);
        Assert.Equal("rgbrgbrgbr", input[0]);
        Assert.Equal("???", input[5]);
    }

    [Fact]
    public void TestPart1()
    {
        Assert.Equal(16, sut.Part1());
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal(-1, sut.Part2());
    }
}