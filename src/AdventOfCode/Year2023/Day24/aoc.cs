namespace AdventOfCode.Year2023.Day24;
public class AoC202324
{
    public AoC202324() : this(Read.InputLines(), Console.Out) { }
    readonly TextWriter writer;
    readonly ImmutableArray<Vector> vectors;
    internal IEnumerable<Vector> Items => vectors;

    public AoC202324(string[] input, TextWriter writer)
    {
        vectors = input.Select(s => Regexes.MyRegex().As<Item>(s)).Select(item => item.ToVector()).ToImmutableArray();
        this.writer = writer;
    }
    public int Part1() => Part1(200000000000000, 400000000000000);

    public int Part1(long min, long max) => Solve(vectors, min, max);
    public long Part2() => SolvePart2(vectors);

    private static int Solve(IReadOnlyList<Vector> vectors, long min, long max)
    => (from i in Range(0, vectors.Count)
        from j in Range(i + 1, vectors.Count - i - 1)
        let v1 = vectors[i]
        let v2 = vectors[j]
        where v1.Slope != v2.Slope
        let x = (v2.Intercept - v1.Intercept) / (v1.Slope - v2.Slope)
        let y = v1.Slope * x + v1.Intercept
        where min <= x && x <= max && min <= y && y <= max
        let t1 = (x - v1.position.x) / v1.velocity.dx
        let t2 = (x - v2.position.x) / v2.velocity.dx
        where t1 >= 0 && t2 >= 0
        select (v1, v2)).Count();

    static long SolvePart2(ImmutableArray<Vector> vectors)
    {
        // Solve using linear algebra (no SMT solver):
        // From (r - p) × (v - dv) = 0, subtract pairs to eliminate r×v and get a linear system in (r, v).

        var v0 = vectors[0];
        var v1 = vectors[1];
        var v2 = vectors[2];

        var eqs = new double[6, 7];

        FillEquations(eqs, 0, v0, v1);
        FillEquations(eqs, 3, v0, v2);

        var sol = SolveLinearSystem(eqs);
        var rx = (long)Math.Round(sol[0]);
        var ry = (long)Math.Round(sol[1]);
        var rz = (long)Math.Round(sol[2]);

        // (vx, vy, vz) are not needed for the output, but we validate the solution.
        var vx = (long)Math.Round(sol[3]);
        var vy = (long)Math.Round(sol[4]);
        var vz = (long)Math.Round(sol[5]);

        var rockPos = new Coordinate(rx, ry, rz);
        var rockVel = new Velocity(vx, vy, vz);

        // Validate on a handful of stones (exact integer check).
        foreach (var stone in vectors.Take(10))
        {
            var a = rockPos - stone.position;
            var b = rockVel - stone.velocity;
            var cross = Cross(a, b);
            if (cross.x != 0 || cross.y != 0 || cross.z != 0)
                throw new InvalidOperationException("Failed to solve rock trajectory");
        }

        return rx + ry + rz;
    }

    static void FillEquations(double[,] eqs, int rowOffset, Vector i, Vector j)
    {
        // r×(vj-vi) + (pj-pi)×v = -(pi×vi - pj×vj)
        var a = j.velocity - i.velocity;   // (vj - vi)
        var b = j.position - i.position;   // (pj - pi)
        var c = Cross(i.position, i.velocity) - Cross(j.position, j.velocity);

        // X component:  0*rx + az*ry - ay*rz + 0*vx - bz*vy + by*vz = -cx
        eqs[rowOffset + 0, 0] = 0;
        eqs[rowOffset + 0, 1] = a.dz;
        eqs[rowOffset + 0, 2] = -a.dy;
        eqs[rowOffset + 0, 3] = 0;
        eqs[rowOffset + 0, 4] = -b.z;
        eqs[rowOffset + 0, 5] = b.y;
        eqs[rowOffset + 0, 6] = -c.x;

        // Y component: -az*rx + 0*ry + ax*rz + bz*vx + 0*vy - bx*vz = -cy
        eqs[rowOffset + 1, 0] = -a.dz;
        eqs[rowOffset + 1, 1] = 0;
        eqs[rowOffset + 1, 2] = a.dx;
        eqs[rowOffset + 1, 3] = b.z;
        eqs[rowOffset + 1, 4] = 0;
        eqs[rowOffset + 1, 5] = -b.x;
        eqs[rowOffset + 1, 6] = -c.y;

        // Z component:  ay*rx - ax*ry + 0*rz - by*vx + bx*vy + 0*vz = -cz
        eqs[rowOffset + 2, 0] = a.dy;
        eqs[rowOffset + 2, 1] = -a.dx;
        eqs[rowOffset + 2, 2] = 0;
        eqs[rowOffset + 2, 3] = -b.y;
        eqs[rowOffset + 2, 4] = b.x;
        eqs[rowOffset + 2, 5] = 0;
        eqs[rowOffset + 2, 6] = -c.z;
    }

    static double[] SolveLinearSystem(double[,] m)
    {
        // 6x7 augmented matrix; Gaussian elimination with partial pivoting.
        const int n = 6;

        for (int col = 0; col < n; col++)
        {
            int pivot = col;
            double best = Math.Abs(m[col, col]);
            for (int r = col + 1; r < n; r++)
            {
                var v = Math.Abs(m[r, col]);
                if (v > best)
                {
                    best = v;
                    pivot = r;
                }
            }

            if (best == 0)
                throw new InvalidOperationException("Singular matrix");

            if (pivot != col)
            {
                for (int c = col; c <= n; c++)
                {
                    (m[col, c], m[pivot, c]) = (m[pivot, c], m[col, c]);
                }
            }

            var div = m[col, col];
            for (int c = col; c <= n; c++)
                m[col, c] /= div;

            for (int r = 0; r < n; r++)
            {
                if (r == col) continue;
                var factor = m[r, col];
                if (factor == 0) continue;
                for (int c = col; c <= n; c++)
                    m[r, c] -= factor * m[col, c];
            }
        }

        var x = new double[n];
        for (int i = 0; i < n; i++)
            x[i] = m[i, n];
        return x;
    }

    static Coordinate Cross(Coordinate a, Velocity b)
        => new(
            a.y * b.dz - a.z * b.dy,
            a.z * b.dx - a.x * b.dz,
            a.x * b.dy - a.y * b.dx
        );

    static Coordinate Cross(Coordinate a, Coordinate b)
        => new(
            a.y * b.z - a.z * b.y,
            a.z * b.x - a.x * b.z,
            a.x * b.y - a.y * b.x
        );

}

readonly record struct Item(long x, long y, long z, int dx, int dy, int dz)
{
    public Vector ToVector() => new(new(x, y, z), new(dx, dy, dz));
}

static partial class Regexes
{
    [GeneratedRegex(@"^(?<x>[^,]+), (?<y>[^,]+), (?<z>[^,]+) @ (?<dx>[^,]+), (?<dy>[^,]+), (?<dz>.+)$")]
    public static partial Regex MyRegex();
}

public class AoC202324Tests
{
    private readonly AoC202324 sut;
    public AoC202324Tests(ITestOutputHelper output)
    {
        var input = Read.SampleLines();
        sut = new AoC202324(input, new TestWriter(output));
    }

    [Fact]
    public void TestParsing()
    {
        Assert.Equal(5, sut.Items.Count());
        // 19, 13, 30 @ -2,  1, -2
        var item = sut.Items.First();
        Assert.Equal(new Vector(new(19, 13, 30), new(-2, 1, -2)), item);
    }

    [Fact]
    public void TestPart1()
    {
        Assert.Equal(2, sut.Part1(7,27));
    }

    [Fact]
    public void TestPart2()
    {
        Assert.Equal(47, sut.Part2());
    }
}

readonly record struct Vector(Coordinate position, Velocity velocity)
{
    public double Slope => (double)velocity.dy / velocity.dx;
    public double Intercept => position.y - Slope * position.x;
}
readonly record struct Velocity(long dx, long dy, long dz)
{
    public static Velocity operator -(Velocity a, Velocity b) => new(a.dx - b.dx, a.dy - b.dy, a.dz - b.dz);
}

readonly record struct Coordinate(long x, long y, long z)
{
    public override string ToString() => $"({x},{y})";

    public static Coordinate operator +(Coordinate left, (int dx, int dy, int dz) p) => new(left.x + p.dx, left.y + p.dy, left.z + p.dz);
    public static Coordinate operator -(Coordinate a, Coordinate b) => new(a.x - b.x, a.y - b.y, a.z - b.z);
    public static Coordinate operator -(Coordinate a, Velocity b) => new(a.x - b.dx, a.y - b.dy, a.z - b.dz);
}

