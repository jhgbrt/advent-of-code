using Microsoft.Z3;
namespace AdventOfCode.Year2026.Day07;
public class AoC202607(string[] input, TextWriter writer)
{
    public AoC202607():this(Read.InputLines(), Console.Out) {}
    internal ImmutableArray<Instruction> Instructions = [.. input.Select(Instruction.Parse)];

    ILookup<string, Instruction> ByName => field ??= Instructions.ToLookup(i => i.Name);

    static IEnumerable<Instruction> Reverse(Instruction instruction) => instruction switch
    {
        From f => [new From(f.Other, -f.Dx, -f.Dy, f.Name)],
        Between b => [new Mirror(b.A, b.Name, b.B), new Mirror(b.B, b.Name, b.A)],
        _ => []
    };

    public string Part1()
    {
        var p = GetLocation(ByName, "SHOVEL") ?? throw new InvalidOperationException("SHOVEL cannot be resolved");
        return $"{p.x},{p.y}";
    }

    // The first description of name that resolves, or null when none does.
    Coordinate? GetLocation(ILookup<string, Instruction> lookup, string name)
    {
        foreach (var instruction in lookup[name])
            if (Resolve(lookup, instruction) is { } location)
                return location;
        return null;
    }

    Coordinate? Resolve(ILookup<string, Instruction> lookup, Instruction instruction) => instruction switch
    {
        At at => at.Position,
        Between b => (GetLocation(lookup, b.A), GetLocation(lookup, b.B)) is ({ } a, { } c) ? Middle(a, c) : null,
        From f => GetLocation(lookup, f.Other) is { } o ? o + (f.Dx, f.Dy) : null,
        Mirror m => (GetLocation(lookup, m.Center), GetLocation(lookup, m.Other)) is ({ } c, { } o) ? new Coordinate(2 * c.x - o.x, 2 * c.y - o.y) : null,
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
    static long LengthSquared(Coordinate a, Coordinate b) => (long)(a.x - b.x) * (a.x - b.x) + (long)(a.y - b.y) * (a.y - b.y);

    // Repeatedly apply every instruction (original and reversed) whose inputs are known,
    // until a full pass adds nothing new. `known` doubles as the visited set.
    internal Dictionary<string, Coordinate> AllLocations(Dictionary<string, Coordinate>? known = null)
    {
        var all = Instructions.Concat(Instructions.SelectMany(Reverse)).ToList();
        known ??= [];
        bool changed;
        do
        {
            changed = false;
            foreach (var i in all)
                if (!known.ContainsKey(i.Name) && Resolve(known, i) is { } p)
                {
                    known[i.Name] = p;
                    changed = true;
                }
        } while (changed);
        return known;
    }

    static Coordinate? Resolve(Dictionary<string, Coordinate> known, Instruction instruction) => instruction switch
    {
        At at => at.Position,
        Between b => known.TryGetValue(b.A, out var a) && known.TryGetValue(b.B, out var c) ? Middle(a, c) : null,
        From f => known.TryGetValue(f.Other, out var o) ? o + (f.Dx, f.Dy) : null,
        Mirror m => known.TryGetValue(m.Center, out var c) && known.TryGetValue(m.Other, out var o) ? new Coordinate(2 * c.x - o.x, 2 * c.y - o.y) : null,
        _ => null
    };

    // Temporary: console plot of all known locations, scaled to 100x50.
    void Plot(Dictionary<string, Coordinate> known)
    {
        int minx = known.Values.Min(p => p.x), maxx = known.Values.Max(p => p.x);
        int miny = known.Values.Min(p => p.y), maxy = known.Values.Max(p => p.y);
        const int W = 100, H = 50;
        var grid = new char[H, W];
        for (int r = 0; r < H; r++) for (int c = 0; c < W; c++) grid[r, c] = '.';
        foreach (var (name, p) in known)
        {
            int c = (int)((long)(p.x - minx) * (W - 1) / Math.Max(1, maxx - minx));
            int r = (int)((long)(p.y - miny) * (H - 1) / Math.Max(1, maxy - miny));
            grid[r, c] = name == "SHOVEL" ? 'S' : '#';
        }
        writer.WriteLine($"x {minx}..{maxx}, y {miny}..{maxy}");
        for (int r = 0; r < H; r++) writer.WriteLine(new string([.. Enumerable.Range(0, W).Select(c => grid[r, c])]));
    }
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
// Name is the mirror image of Other through Center (a reversed Between)
record Mirror(string Name, string Center, string Other) : Instruction(Name);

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