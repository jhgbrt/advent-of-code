using System.Numerics;

namespace AdventOfCode.Year2015.Day24;

public class AoC201524
{
    public static string[] input = Read.InputLines();
    static int[] weights = (from line in input select int.Parse(line)).ToArray();

    public object Part1() => Solve(groups: 3);
    public object Part2() => Solve(groups: 4);

    static BigInteger Solve(int groups)
    {
        var ws = weights.OrderByDescending(x => x).ToArray();
        int n = ws.Length;
        int target = ws.Sum() / groups;

        if (n > 63)
            throw new InvalidOperationException("Too many weights for bitmask optimization");

        ulong allMask = (1UL << n) - 1;

        var memo = new Dictionary<(ulong mask, int groupsLeft), bool>(1 << 20);

        bool CanPartition(ulong mask, int groupsLeft)
        {
            if (groupsLeft == 1) return true;
            if (memo.TryGetValue((mask, groupsLeft), out var cached)) return cached;

            bool result = FindSubset(0, target, 0);
            memo[(mask, groupsLeft)] = result;
            return result;

            bool FindSubset(int start, int sumLeft, ulong pick)
            {
                if (sumLeft == 0)
                    return CanPartition(mask ^ pick, groupsLeft - 1);

                for (int i = start; i < n; i++)
                {
                    ulong bit = 1UL << i;
                    if ((mask & bit) == 0) continue;

                    int w = ws[i];
                    if (w > sumLeft) continue;

                    if (FindSubset(i + 1, sumLeft - w, pick | bit))
                        return true;
                }

                return false;
            }
        }

        for (int size = 1; size <= n; size++)
        {
            BigInteger bestForSize = 0;

            void Search(int start, int left, int sumLeft, BigInteger qe, ulong pick)
            {
                if (sumLeft == 0 && left == 0)
                {
                    if (CanPartition(allMask ^ pick, groups - 1))
                    {
                        if (bestForSize == 0 || qe < bestForSize) bestForSize = qe;
                    }
                    return;
                }

                if (left == 0 || sumLeft <= 0) return;

                for (int i = start; i < n; i++)
                {
                    int w = ws[i];
                    if (w > sumLeft) continue;

                    var qe2 = qe * w;
                    if (bestForSize != 0 && qe2 >= bestForSize) continue;

                    Search(i + 1, left - 1, sumLeft - w, qe2, pick | (1UL << i));
                }
            }

            Search(0, size, target, BigInteger.One, 0);

            if (bestForSize != 0)
                return bestForSize;
        }

        throw new InvalidOperationException("No solution found");
    }
}