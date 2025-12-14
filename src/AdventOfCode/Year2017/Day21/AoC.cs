namespace AdventOfCode.Year2017.Day21;

public class AoC201721
{
    static Rule[] rules = Read.InputLines().Select(Rule.Parse).ToArray();
    static Dictionary<string, char[,]> ruleLookup = BuildRuleLookup(rules);
    static char[,] input = ".#.\r\n..#\r\n###".ReadLines().ToRectangular();
    public object Part1() => new ExpandingGrid(input).Expand(ruleLookup, 5).Count('#');
    public object Part2() => new ExpandingGrid(input).Expand(ruleLookup, 18).Count('#');

    static Dictionary<string, char[,]> BuildRuleLookup(Rule[] rules)
    {
        var lookup = new Dictionary<string, char[,]>();
        foreach (var rule in rules)
        {
            var source = rule.Source;
            // Add all 8 transformations (4 rotations × 2 flip states)
            for (int rotation = 0; rotation < 4; rotation++)
            {
                for (int flip = 0; flip < 2; flip++)
                {
                    var transformed = source.Transform(rotation, flip == 1);
                    var key = transformed.ToKey();
                    lookup[key] = rule.Result;
                }
            }
        }
        return lookup;
    }
}
class ExpandingGrid
{
    private readonly char[,] _grid;

    public ExpandingGrid(char[,] grid)
    {
        _grid = grid;
    }

    public ExpandingGrid Expand(Dictionary<string, char[,]> ruleLookup, int times)
    {
        var g = this;
        for (int i = 0; i < times; i++) g = g.Expand(ruleLookup);
        return g;
    }
    public ExpandingGrid Expand(Dictionary<string, char[,]> ruleLookup)
    {
        var inputSize = _grid.GetUpperBound(0) + 1;
        var inputSquareSize = inputSize % 2 == 0 ? 2 : 3;
        var pixelsPerSmallSquare = inputSquareSize * inputSquareSize;
        var inputPixels = inputSize * inputSize;
        var nofSquares = inputPixels / pixelsPerSmallSquare;
        var outputSquareSize = inputSquareSize + 1;
        var outputPixels = outputSquareSize * outputSquareSize * nofSquares;

        var q =
            from square in _grid.Squares(inputSquareSize)
            let key = square.ToKey()
            select ruleLookup[key];

        var result = q.Assemble(outputSquareSize, (int)Math.Sqrt(outputPixels));
        return new ExpandingGrid(result);
    }

    public int Count(char c)
    {
        return _grid.OfType<char>().Count(x => x == c);
    }

    public override string ToString()
    {
        return string.Join(Environment.NewLine, _grid.FromRectangular());
    }
}
class Rule
{
    private readonly char[,] _source;
    private readonly char[,] _result;

    public Rule(string[] source, string[] result)
    {
        _source = source.ToRectangular();
        _result = result.ToRectangular();
    }

    public int Size => _source.GetUpperBound(0) + 1;

    public static Rule Parse(string rule)
    {
        var parts = rule.Split(" => ");
        return new Rule(parts[0].Split('/'), parts[1].Split('/'));
    }

    public char[,] Source => _source;
    public char[,] Result => _result;

    public bool IsMatch(string input) => IsMatch(input.ReadLines().ToRectangular());
    public bool IsMatch(char[,] input)
    {
        var inputKey = input.ToKey();
        // Check all 8 transformations
        for (int rotation = 0; rotation < 4; rotation++)
        {
            for (int flip = 0; flip < 2; flip++)
            {
                var transformed = _source.Transform(rotation, flip == 1);
                if (transformed.ToKey() == inputKey)
                    return true;
            }
        }
        return false;
    }

    public override string ToString()
    {
        return $"{string.Join("/", _source.FromRectangular())} => {string.Join("/", _result.FromRectangular())}";
    }
}
static class Extensions
{
    public static IEnumerable<string> ReadLines(this string s)
    {
        using (var reader = new StringReader(s))
        {
            foreach (var line in reader.ReadLines()) yield return line;
        }
    }

    public static IEnumerable<string> ReadLines(this TextReader reader)
    {
        while (reader.Peek() >= 0) yield return reader.ReadLine()!;
    }

    public static char[,] ToRectangular(this IEnumerable<string> lines)
        => lines.Select(s => s.ToCharArray()).ToArray().ToRectangular();

    public static string[] FromRectangular(this char[,] array)
        => array.ToJagged().Select(s => new string(s)).ToArray();

    static T[][] ToJagged<T>(this T[,] input)
    {
        var rows = input.GetUpperBound(0) + 1;
        var cols = input.GetUpperBound(1) + 1;
        var result = new T[rows][];
        for (var i = 0; i < rows; i++)
        {
            result[i] = new T[cols];
            for (var j = 0; j < cols; j++)
            {
                result[i][j] = input[i, j];
            }
        }
        return result;
    }

    static T[,] ToRectangular<T>(this T[][] arrays)
    {
        int length = arrays.Max(a => a.Length);
        T[,] ret = new T[arrays.Length, length];
        for (int i = 0; i < arrays.Length; i++)
        {
            var array = arrays[i];
            for (int j = 0; j < arrays[i].Length; j++)
            {
                ret[i, j] = array[j];
            }
        }
        return ret;
    }

    public static T[,] Transform<T>(this T[,] src, int rotations, bool flip)
    {
        T[,] result = src;
        for (int i = 0; i < rotations; i++)
            result = result.Rotate();
        if (flip)
            result = result.Flip();
        return result;
    }

    static T[,] Rotate<T>(this T[,] src)
    {
        var width = src.GetUpperBound(0) + 1;
        var height = src.GetUpperBound(1) + 1;
        var dst = new T[height, width];
        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                dst[height - (row + 1), col] = src[col, row];
            }
        }
        return dst;
    }

    public static T[,] Flip<T>(this T[,] src)
    {
        return src.ToJagged().Select(x => x.Reverse().ToArray()).ToArray().ToRectangular();
    }

    public static bool AllEqual(this char[,] src, char[,] other)
    {
        if (src.GetUpperBound(0) != other.GetUpperBound(0)
            || src.GetUpperBound(1) != other.GetUpperBound(1))
            return false;
        var width = src.GetUpperBound(0) + 1;
        var height = src.GetUpperBound(1) + 1;
        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                if (other[col, row] != src[col, row]) return false;
            }
        }
        return true;
    }

    public static string ToKey(this char[,] grid)
    {
        var width = grid.GetUpperBound(0) + 1;
        var height = grid.GetUpperBound(1) + 1;
        var chars = new char[width * height];
        int index = 0;
        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                chars[index++] = grid[col, row];
            }
        }
        return new string(chars);
    }

    public static bool IsSquare<T>(this T[,] src) => src.GetUpperBound(0) == src.GetUpperBound(1);

    public static IEnumerable<T[,]> Squares<T>(this T[,] src, int size)
    {
        if (!src.IsSquare())
            throw new Exception("should be square");
        var outerSize = src.GetUpperBound(0) + 1;
        if (outerSize % size != 0) throw new Exception($"{outerSize} can't be divided in squares of size {size}");

        var n = outerSize / size;
        for (var rowOffset = 0; rowOffset < n; rowOffset++)
            for (var colOffset = 0; colOffset < n; colOffset++)
            {
                var result = new T[size, size];
                for (int row = 0; row < size; row++)
                    for (int col = 0; col < size; col++)
                        result[col, row] = src[col + colOffset * size, row + rowOffset * size];
                yield return result;
            }
    }

    public static T[,] Assemble<T>(this IEnumerable<T[,]> items, int smallSquareSize, int totalSquareSize)
    {
        var result = new T[totalSquareSize, totalSquareSize];
        using (var enumerator = items.GetEnumerator())
        {
            for (var rowOffset = 0; rowOffset < totalSquareSize / smallSquareSize; rowOffset++)
                for (var colOffset = 0; colOffset < totalSquareSize / smallSquareSize; colOffset++)
                {
                    enumerator.MoveNext();
                    var input = enumerator.Current;
                    for (int row = 0; row < smallSquareSize; row++)
                        for (int col = 0; col < smallSquareSize; col++)
                        {
                            result[col + colOffset * smallSquareSize, row + rowOffset * smallSquareSize] = input[col, row];
                        }
                }
        }
        return result;
    }

    public static T[,] Repeat<T>(this T[,] input, int i)
    {
        if (!input.IsSquare())
            throw new Exception("should be square");
        var size = input.GetUpperBound(0) + 1;
        var result = new T[size * i, size * i];
        for (var rowOffset = 0; rowOffset < i; rowOffset++)
            for (var colOffset = 0; colOffset < i; colOffset++)
            {
                for (int row = 0; row < size; row++)
                    for (int col = 0; col < size; col++)
                        result[col + colOffset * size, row + rowOffset * size] = input[col, row];
            }
        return result;
    }
}