namespace AdventOfCode.Year2022.Day16;

public class AoC202216
{
    static Regex regex = new(@"Valve (?<src>[A-Z]+) has flow rate=(?<rate>\d+); tunnel[s]? lead[s]? to valves? (?<dest>[A-Z ,]*)");

    static string[] input = Read.InputLines();

    static Valve[] valves = (from line in input
                             let match = regex.Match(line)
                             let src = match.Groups["src"].Value
                             let rate = int.Parse(match.Groups["rate"].Value)
                             let dest = match.Groups["dest"].Value.Split(", ")
                             select new Valve(src, rate, dest)).ToArray();

    static Dictionary<string, Valve> valvesByName = valves.ToDictionary(v => v.name);
    static string start = "AA";

    static string[] usefulNames = [start, .. valves.Where(v => v.rate > 0).Select(v => v.name)];
    static Dictionary<string, int> usefulIndex = usefulNames.Select((n, i) => (n, i)).ToDictionary(x => x.n, x => x.i);

    static int[,] dist = BuildDistances();
    static int[] rates = usefulNames.Skip(1).Select(n => valvesByName[n].rate).ToArray();

    public int Part1() => MaxPressure(30);

    public int Part2() => MaxPressureWithElephant(26);

    static int[,] BuildDistances()
    {
        var result = new int[usefulNames.Length, usefulNames.Length];

        foreach (var (srcName, srcIdx) in usefulIndex)
        {
            var d = BfsDistances(srcName);
            foreach (var (dstName, dstIdx) in usefulIndex)
            {
                result[srcIdx, dstIdx] = d[dstName];
            }
        }

        return result;
    }

    static Dictionary<string, int> BfsDistances(string source)
    {
        var q = new Queue<string>();
        var dist = new Dictionary<string, int>(valves.Length) { [source] = 0 };
        q.Enqueue(source);

        while (q.Count > 0)
        {
            var cur = q.Dequeue();
            var curDist = dist[cur];
            foreach (var next in valvesByName[cur].destinations)
            {
                if (dist.TryAdd(next, curDist + 1))
                {
                    q.Enqueue(next);
                }
            }
        }

        return dist;
    }

    static int MaxPressure(int minutes)
    {
        int n = rates.Length;
        var memo = new Dictionary<int, int>(1 << 20);

        int Dfs(int pos, int time, int openedMask)
        {
            int key = (openedMask << 10) | (pos << 5) | time;
            if (memo.TryGetValue(key, out var cached))
                return cached;

            int best = 0;
            for (int i = 0; i < n; i++)
            {
                int bit = 1 << i;
                if ((openedMask & bit) != 0) continue;

                int travel = dist[pos, i + 1];
                int remaining = time - travel - 1;
                if (remaining <= 0) continue;

                int gain = rates[i] * remaining;
                int score = gain + Dfs(i + 1, remaining, openedMask | bit);
                if (score > best) best = score;
            }

            memo[key] = best;
            return best;
        }

        return Dfs(0, minutes, 0);
    }

    static int MaxPressureWithElephant(int minutes)
    {
        int n = rates.Length;
        int allMask = (1 << n) - 1;
        var bestByMask = new int[allMask + 1];

        void Explore(int pos, int time, int openedMask, int score)
        {
            if (score > bestByMask[openedMask])
                bestByMask[openedMask] = score;

            for (int i = 0; i < n; i++)
            {
                int bit = 1 << i;
                if ((openedMask & bit) != 0) continue;

                int travel = dist[pos, i + 1];
                int remaining = time - travel - 1;
                if (remaining <= 0) continue;

                Explore(i + 1, remaining, openedMask | bit, score + rates[i] * remaining);
            }
        }

        Explore(0, minutes, 0, 0);

        // Turn exact-mask best into "best achievable within mask".
        for (int bit = 0; bit < n; bit++)
        {
            for (int mask = 0; mask <= allMask; mask++)
            {
                if ((mask & (1 << bit)) != 0)
                {
                    var other = bestByMask[mask ^ (1 << bit)];
                    if (other > bestByMask[mask]) bestByMask[mask] = other;
                }
            }
        }

        int best = 0;
        for (int mask = 0; mask <= allMask; mask++)
        {
            int score = bestByMask[mask] + bestByMask[allMask ^ mask];
            if (score > best) best = score;
        }

        return best;
    }
}

record Valve(string name, int rate, string[] destinations) : IComparable<Valve>
{
    public int CompareTo(Valve? other) => (rate == other!.rate) ? name.CompareTo(other!.name) : rate.CompareTo(other.rate);
}
