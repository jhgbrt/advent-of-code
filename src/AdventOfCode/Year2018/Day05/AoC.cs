namespace AdventOfCode.Year2018.Day05;

public class AoC201805
{
    static string input = Read.InputLines().First();

    public object Part1() => Part1(input);
    public object Part2() => Part2(input);

    public static int Part1(string input) => React(input.AsSpan(), ignoreLower: '\0');

    public static int Part2(string input)
    {
        int best = int.MaxValue;
        var span = input.AsSpan();
        for (char c = 'a'; c <= 'z'; c++)
        {
            var len = React(span, c);
            if (len < best) best = len;
        }
        return best;
    }

    static int React(ReadOnlySpan<char> input, char ignoreLower)
    {
        // stack-based reaction, O(n)
        Span<char> stack = input.Length <= 4096 ? stackalloc char[input.Length] : new char[input.Length];
        int top = 0;

        for (int i = 0; i < input.Length; i++)
        {
            var c = input[i];

            if (ignoreLower != '\0')
            {
                var lower = (char)(c | (char)0x20);
                if (lower == ignoreLower) continue;
            }

            if (top > 0 && ((stack[top - 1] ^ c) == 32))
            {
                top--;
            }
            else
            {
                stack[top++] = c;
            }
        }

        return top;
    }
}