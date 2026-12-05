namespace AdventOfCode.Year2026.Day05;

public class AoC202605(string[] input, TextWriter writer)
{
    public AoC202605() : this(Read.InputLines(), Console.Out) {}

    internal Button[] Buttons { get; } = [.. input[0].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Button.Parse)];

    public long Part1() => Reachable(3).Sum();

    // Any number of presses: a flood fill over the at most 10,000 values the screen can show.
    // A press that would go past four digits does nothing; the unchanged value is already reached.
    public long Part2()
    {
        const int max = 9999;
        var seen = new bool[max + 1];
        var stack = new Stack<int>();
        seen[0] = true;
        stack.Push(0);
        long sum = 0;
        while (stack.TryPop(out var value))
        {
            sum += value;
            foreach (var button in Buttons)
            {
                var v = button.Apply(value);
                if (v <= max && !seen[v]) { seen[v] = true; stack.Push((int)v); }
            }
        }
        return sum;
    }

    // At most `presses` presses: breadth first, so each value is expanded once, at its fewest presses.
    internal HashSet<long> Reachable(int presses)
    {
        HashSet<long> reached = [0];
        List<long> frontier = [0];
        for (int k = 0; k < presses && frontier.Count > 0; k++)
        {
            List<long> next = [];
            foreach (var value in frontier)
                foreach (var button in Buttons)
                {
                    var v = button.Apply(value);
                    if (reached.Add(v)) next.Add(v);
                }
            frontier = next;
        }
        return reached;
    }
}

enum Op { Append, Multiply, Divide, Replace, Oct, Backspace }

readonly record struct Button(Op Op, long A = 0, long B = 0)
{
    public static Button Parse(string token)
    {
        var s = token.AsSpan().Trim("[]");
        return s switch
        {
            "oct" => new(Op.Oct),
            "bksp" => new(Op.Backspace),
            ['*', .. var a] => new(Op.Multiply, long.Parse(a)),
            ['/', .. var a] => new(Op.Divide, long.Parse(a)),
            _ when s.IndexOf("->") is var i and >= 0 => new(Op.Replace, Digit(s[..i]), Digit(s[(i + 2)..])),
            _ => new(Op.Append, long.Parse(s))
        };

        long Digit(ReadOnlySpan<char> d) => d is [>= '0' and <= '9' and var c]
            ? c - '0'
            : throw new FormatException($"expected a single digit in {token}");
    }

    public long Apply(long value) => Op switch
    {
        Op.Append => value == 0 ? A : value * PowerOf10Above(A) + A,
        Op.Multiply => value * A,
        Op.Divide => value / A,
        Op.Replace => ReplaceDigit(value, A, B),
        Op.Oct => ToOctalDigits(value),
        Op.Backspace => value / 10,
        _ => throw new UnreachableException()
    };

    // smallest power of 10 greater than n: the factor that shifts value left by the digits of n
    static long PowerOf10Above(long n)
    {
        long p = 10;
        while (p <= n) p *= 10;
        return p;
    }

    static long ReplaceDigit(long value, long a, long b)
    {
        long result = 0, place = 1;
        do
        {
            var d = value % 10;
            result += (d == a ? b : d) * place;
            place *= 10;
            value /= 10;
        } while (value > 0);
        return result;
    }

    static long ToOctalDigits(long value)
    {
        long result = 0, place = 1;
        while (value > 0)
        {
            result += value % 8 * place;
            place *= 10;
            value /= 8;
        }
        return result;
    }

    public override string ToString() => Op switch
    {
        Op.Append => $"[{A}]",
        Op.Multiply => $"[*{A}]",
        Op.Divide => $"[/{A}]",
        Op.Replace => $"[{A}->{B}]",
        Op.Oct => "[oct]",
        Op.Backspace => "[bksp]",
        _ => throw new UnreachableException()
    };
}

public class AoC202605Tests
{
    private readonly AoC202605 sut;
    public AoC202605Tests(ITestOutputHelper output)
    {
        var input = Read.SampleLines();
        sut = new AoC202605(input, new TestWriter(output));
    }

    [Fact]
    public void TestParsing()
    {
        Assert.Equal(6, sut.Buttons.Length);
        Assert.Equal(new Button(Op.Append, 9), sut.Buttons[0]);
        Assert.Equal(new Button(Op.Multiply, 9), sut.Buttons[1]);
        Assert.Equal(new Button(Op.Divide, 2), sut.Buttons[2]);
        Assert.Equal(new Button(Op.Replace, 1, 9), sut.Buttons[3]);
        Assert.Equal(new Button(Op.Oct), sut.Buttons[4]);
        Assert.Equal(new Button(Op.Backspace), sut.Buttons[5]);
        Assert.Equal("[9] [*9] [/2] [1->9] [oct] [bksp]", string.Join(' ', sut.Buttons));
    }

    // the examples from the puzzle text
    [Theory]
    [InlineData("[3]", 0, 3)]
    [InlineData("[3]", 3, 33)]
    [InlineData("[*11]", 0, 0)]
    [InlineData("[*11]", 123, 1353)]
    [InlineData("[/7]", 118, 16)]
    [InlineData("[/7]", 16, 2)]
    [InlineData("[1->8]", 101, 808)]
    [InlineData("[0->8]", 0, 8)]
    [InlineData("[oct]", 123, 173)]
    [InlineData("[oct]", 173, 255)]
    [InlineData("[bksp]", 26, 2)]
    [InlineData("[bksp]", 2, 0)]
    [InlineData("[bksp]", 0, 0)]
    public void TestApply(string button, long value, long expected)
    {
        Assert.Equal(expected, Button.Parse(button).Apply(value));
    }

    // the list of reachable numbers from the puzzle text
    [Fact]
    public void TestReachable()
    {
        long[] expected = [0, 1, 2, 4, 5, 8, 9, 11, 13, 36, 40, 49, 81, 89, 99, 119, 121, 143, 729, 819, 891, 999];
        Assert.Equal(expected, sut.Reachable(3).Order());
    }

    [Fact]
    public void TestPart1()
    {
        Assert.Equal(4268, sut.Part1());
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal(35332647, sut.Part2());
    }
}
