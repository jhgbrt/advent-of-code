namespace AdventOfCode.Year2020.Day15;

public class AoC202015
{
    static int[] input = new[] { 0, 1, 4, 13, 15, 12, 16 };
    public object Part1() => Run(input, 2020);
    public object Part2() => Run(input, 30000000);

    internal static long Run(int[] input, int max)
    {
        // Use array instead of dictionary - much faster for dense integer keys
        var lastSeen = new int[max];
        Array.Fill(lastSeen, -1);
        
        for (int i = 0; i < input.Length - 1; i++)
        {
            lastSeen[input[i]] = i;
        }
        
        int last = input[^1];
        
        for (int i = input.Length - 1; i < max - 1; i++)
        {
            int prev = lastSeen[last];
            lastSeen[last] = i;
            last = prev == -1 ? 0 : i - prev;
        }
        
        return last;
    }
}