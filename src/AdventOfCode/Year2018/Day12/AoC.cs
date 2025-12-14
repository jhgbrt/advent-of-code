namespace AdventOfCode.Year2018.Day12;

public class AoC201812
{
    static string[] input = Read.InputLines();

    public object Part1() => Part1(input, 20);
    public object Part2() => Part2(input);

    public static int Part1(string[] input, long generations)
    {
        var state = ParseInitial(input[0]);
        var rules = ParseRules(input);

        for (long g = 0; g < generations; g++)
            state = Step(state, rules);

        return (int)Sum(state);
    }

    public static long Part2(string[] input)
    {
        const long target = 50_000_000_000;

        var state = ParseInitial(input[0]);
        var rules = ParseRules(input);

        long gen = 0;
        long prevSum = Sum(state);
        var prevShape = Shape(state);

        while (gen < target)
        {
            gen++;
            state = Step(state, rules);

            var sum = Sum(state);
            var shape = Shape(state);

            if (shape.SequenceEqual(prevShape))
            {
                var delta = sum - prevSum;
                return sum + (target - gen) * delta;
            }

            prevSum = sum;
            prevShape = shape;
        }

        return Sum(state);
    }

    static HashSet<int> ParseInitial(string header)
    {
        var initialState = header.AsSpan(15);
        var set = new HashSet<int>();
        for (int i = 0; i < initialState.Length; i++)
            if (initialState[i] == '#') set.Add(i);
        return set;
    }

    static bool[] ParseRules(string[] input)
    {
        var rules = new bool[32];
        foreach (var line in input.Skip(2))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(" => ");
            if (parts[1][0] != '#') continue;

            int mask = 0;
            for (int i = 0; i < 5; i++)
            {
                mask = (mask << 1) | (parts[0][i] == '#' ? 1 : 0);
            }
            rules[mask] = true;
        }
        return rules;
    }

    static HashSet<int> Step(HashSet<int> state, bool[] rules)
    {
        int min = int.MaxValue;
        int max = int.MinValue;
        foreach (var p in state)
        {
            if (p < min) min = p;
            if (p > max) max = p;
        }

        var next = new HashSet<int>();
        for (int i = min - 2; i <= max + 2; i++)
        {
            int mask = 0;
            mask = (mask << 1) | (state.Contains(i - 2) ? 1 : 0);
            mask = (mask << 1) | (state.Contains(i - 1) ? 1 : 0);
            mask = (mask << 1) | (state.Contains(i) ? 1 : 0);
            mask = (mask << 1) | (state.Contains(i + 1) ? 1 : 0);
            mask = (mask << 1) | (state.Contains(i + 2) ? 1 : 0);

            if (rules[mask]) next.Add(i);
        }
        return next;
    }

    static long Sum(HashSet<int> state)
    {
        long sum = 0;
        foreach (var p in state) sum += p;
        return sum;
    }

    static int[] Shape(HashSet<int> state)
    {
        int min = int.MaxValue;
        foreach (var p in state)
            if (p < min) min = p;

        var arr = new int[state.Count];
        int idx = 0;
        foreach (var p in state)
            arr[idx++] = p - min;

        Array.Sort(arr);
        return arr;
    }

    // Kept for existing specs; optimized but string-based.
    public static string Transform(string input, (string pattern, char r)[] rules)
    {
        var map = new bool[32];
        foreach (var (pattern, r) in rules)
        {
            if (r != '#') continue;
            int mask = 0;
            for (int i = 0; i < 5; i++)
                mask = (mask << 1) | (pattern[i] == '#' ? 1 : 0);
            map[mask] = true;
        }

        var result = new char[input.Length];
        Array.Fill(result, '.');

        for (int i = 2; i < input.Length - 2; i++)
        {
            int mask = 0;
            mask = (mask << 1) | (input[i - 2] == '#' ? 1 : 0);
            mask = (mask << 1) | (input[i - 1] == '#' ? 1 : 0);
            mask = (mask << 1) | (input[i] == '#' ? 1 : 0);
            mask = (mask << 1) | (input[i + 1] == '#' ? 1 : 0);
            mask = (mask << 1) | (input[i + 2] == '#' ? 1 : 0);

            if (map[mask]) result[i] = '#';
        }

        return new string(result);
    }
}