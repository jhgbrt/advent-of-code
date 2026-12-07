using Microsoft.Z3;
namespace AdventOfCode.Year2026.Day07;
public class AoC202607(string[] input, TextWriter writer)
{
    public AoC202607():this(Read.InputLines(), Console.Out) {}
    internal ImmutableArray<Instruction> Instructions = [.. input.Select(Instruction.Parse)];

    ILookup<string, Instruction> ByName => field ??= Instructions.ToLookup(i => i.Name);

    public string Part1()
    {
        var p = GetLocation("SHOVEL") ?? throw new InvalidOperationException("SHOVEL cannot be resolved");
        return $"{p.x},{p.y}";
    }

    // The first description of name that resolves, or null when none does.
    Coordinate? GetLocation(string name)
    {
        foreach (var instruction in ByName[name])
            if (Resolve(instruction) is { } location)
                return location;
        return null;
    }

    Coordinate? Resolve(Instruction instruction) => instruction switch
    {
        At at => at.Position,
        Between b => (GetLocation(b.A), GetLocation(b.B)) is ({ } a, { } c) ? Middle(a, c) : null,
        From f => GetLocation(f.Other) is { } o ? o + (f.Dx, f.Dy) : null,
        _ => null
    };

    static Coordinate Middle(Coordinate a, Coordinate b) => new((a.x + b.x) / 2, (a.y + b.y) / 2);
    // Solve all instructions together as a system of linear equations; X is the literal location named X.
    // Also checks that X's location is the only possible one.
    public string Part2()
    {
        using var ctx = new Context();
        var solver = ctx.MkSolver();
        var names = Instructions.SelectMany(Names).Distinct();
        var vars = names.ToDictionary(n => n, n => (x: (ArithExpr)ctx.MkRealConst($"{n}.x"), y: (ArithExpr)ctx.MkRealConst($"{n}.y")));
        if (!vars.ContainsKey("X")) return "-1";
        solver.Add([.. Instructions.SelectMany(i => Equations(ctx, vars, i))]);
        if (solver.Check() != Status.SATISFIABLE) return "-1";

        var (x, y) = vars["X"];
        var vx = (RatNum)solver.Model.Evaluate(x);
        var vy = (RatNum)solver.Model.Evaluate(y);

        // Unique? Ask for a solution where X is somewhere else.
        solver.Add(ctx.MkOr(ctx.MkNot(ctx.MkEq(x, vx)), ctx.MkNot(ctx.MkEq(y, vy))));
        if (solver.Check() != Status.UNSATISFIABLE)
            throw new InvalidOperationException("X's location is not unique");

        return $"{vx},{vy}";
    }

    static IEnumerable<BoolExpr> Equations(Context ctx, Dictionary<string, (ArithExpr x, ArithExpr y)> v, Instruction i) => i switch
    {
        // N = (x, y)
        At at => [ctx.MkEq(v[at.Name].x, ctx.MkReal(at.Position.x)), ctx.MkEq(v[at.Name].y, ctx.MkReal(at.Position.y))],
        // N - O = (dx, dy)
        From f => [ctx.MkEq(ctx.MkSub(v[f.Name].x, v[f.Other].x), ctx.MkReal(f.Dx)), ctx.MkEq(ctx.MkSub(v[f.Name].y, v[f.Other].y), ctx.MkReal(f.Dy))],
        // 2N = A + B
        Between b => [ctx.MkEq(ctx.MkMul(ctx.MkReal(2), v[b.Name].x), ctx.MkAdd(v[b.A].x, v[b.B].x)),
                      ctx.MkEq(ctx.MkMul(ctx.MkReal(2), v[b.Name].y), ctx.MkAdd(v[b.A].y, v[b.B].y))],
        _ => []
    };

    static IEnumerable<string> Names(Instruction i) => i switch
    {
        From f => [f.Name, f.Other],
        Between b => [b.Name, b.A, b.B],
        _ => [i.Name]
    };
}

abstract record Instruction(string Name)
{
    public static Instruction Parse(string line)
    {
        if (Regexes.At().Match(line) is { Success: true } at)
            return new At(at.Groups["name"].Value, new(int.Parse(at.Groups["x"].Value), int.Parse(at.Groups["y"].Value)));
        if (Regexes.From().Match(line) is { Success: true } from)
            return new From(from.Groups["name"].Value, int.Parse(from.Groups["dx"].Value), int.Parse(from.Groups["dy"].Value), from.Groups["other"].Value);
        if (Regexes.Between().Match(line) is { Success: true } between)
            return new Between(between.Groups["name"].Value, between.Groups["a"].Value, between.Groups["b"].Value);
        throw new FormatException(line);
    }
}
// X is at 123,456
record At(string Name, Coordinate Position) : Instruction(Name);
// Y is -2,+8 from X
record From(string Name, int Dx, int Dy, string Other) : Instruction(Name);
// Z is between X and Y
record Between(string Name, string A, string B) : Instruction(Name);

static partial class Regexes
{
    [GeneratedRegex(@"^(?<name>[A-Z]+) is at (?<x>-?\d+),(?<y>-?\d+)$")]
    public static partial Regex At();
    [GeneratedRegex(@"^(?<name>[A-Z]+) is (?<dx>[+-]\d+),(?<dy>[+-]\d+) from (?<other>[A-Z]+)$")]
    public static partial Regex From();
    [GeneratedRegex(@"^(?<name>[A-Z]+) is between (?<a>[A-Z]+) and (?<b>[A-Z]+)$")]
    public static partial Regex Between();
}

public class AoC202607Tests
{
    private readonly AoC202607 sut;
    public AoC202607Tests(ITestOutputHelper output)
    {
        var input = Read.SampleLines();
        sut = new AoC202607(input, new TestWriter(output));
    }

    [Fact]
    public void TestParsing()
    {
        Assert.Equal(8, sut.Instructions.Length);
        Assert.Equal(new At("A", new(10606, 13707)), sut.Instructions[0]);
        Assert.Equal(new From("B", 17, -161, "A"), sut.Instructions[1]);
        Assert.Equal(new From("G", 0, 0, "H"), sut.Instructions[4]);
        Assert.Equal(new Between("SHOVEL", "F", "C"), sut.Instructions[5]);
    }

    [Fact]
    public void TestPart1()
    {
        Assert.Equal("10185,13797", sut.Part1());
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal("-1", sut.Part2());
    }
}