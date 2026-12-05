using System.Security.Cryptography;
using System.Collections.Concurrent;

namespace AdventOfCode.Year2016.Day05;

public class AoC201605
{
    public static string input = "ugkcyxxp";
    
    private (string, string)? _cache;

    public object Part1() 
    {
        _cache ??= new Cracker().GenerateBothPasswords(input, 8);
        return _cache.Value.Item1;
    }
    
    public object Part2() 
    {
        _cache ??= new Cracker().GenerateBothPasswords(input, 8);
        return _cache.Value.Item2;
    }
}

class Cracker
{
    public bool StartsWith5Zeroes(ReadOnlySpan<byte> hash) => hash[0] == 0 && hash[1] == 0 && hash[2] < 16;

    internal (string, string) GenerateBothPasswords(string input, int length)
    {
        var dooridBytes = Encoding.ASCII.GetBytes(input);
        
        // Collect all valid hashes in parallel
        var validHashes = new ConcurrentBag<(int index, byte pos, byte val)>();
        int batchSize = 100000;
        int currentBatch = 0;
        
        // Keep searching until we have enough for both parts
        while (true)
        {
            int startIndex = currentBatch * batchSize;
            int endIndex = startIndex + batchSize;
            
            Parallel.For(startIndex, endIndex, () => (new byte[dooridBytes.Length + 10], new byte[16]),
                (i, state, local) =>
                {
                    var (buffer, hash) = local;
                    dooridBytes.CopyTo(buffer, 0);
                    
                    int numLen = WriteInt(buffer.AsSpan(dooridBytes.Length), i);
                    MD5.TryHashData(buffer.AsSpan(0, dooridBytes.Length + numLen), hash, out _);
                    
                    if (StartsWith5Zeroes(hash))
                    {
                        validHashes.Add((i, hash[2], (byte)(hash[3] >> 4)));
                    }
                    
                    return local;
                },
                _ => { });
            
            // Check if we have enough results - avoid repeated sorting
            if (validHashes.Count < 8)
            {
                currentBatch++;
                continue;
            }
            
            var sorted = validHashes.OrderBy(x => x.index).ToList();
            
            // Check Part 2: need all 8 positions filled
            var positions = new bool[8];
            int filled = 0;
            foreach (var item in sorted)
            {
                byte pos = item.pos;
                if (pos < 8 && !positions[pos])
                {
                    positions[pos] = true;
                    filled++;
                    if (filled == 8) break;
                }
            }
            
            if (filled == 8)
            {
                // Build results
                var result1 = new char[length];
                var result2 = new char[length];
                Array.Fill(result2, '_');
                
                int found1 = 0;
                foreach (var item in sorted)
                {
                    if (found1 < length)
                    {
                        result1[found1++] = GetHexChar(item.pos);
                    }
                    
                    if (item.pos < 8 && result2[item.pos] == '_')
                    {
                        result2[item.pos] = GetHexChar(item.val);
                    }
                }
                
                return (new string(result1), new string(result2));
            }
            
            currentBatch++;
        }
    }

    internal string GeneratePassword1(string input, int length)
    {
        var result = new char[length];
        var dooridBytes = Encoding.ASCII.GetBytes(input);
        var buffer = new byte[dooridBytes.Length + 10];
        dooridBytes.CopyTo(buffer, 0);

        Span<byte> hash = stackalloc byte[16];

        int i = 0;
        int found = 0;

        while (found < length)
        {
            int numLen = WriteInt(buffer.AsSpan(dooridBytes.Length), i);
            MD5.TryHashData(buffer.AsSpan(0, dooridBytes.Length + numLen), hash, out _);

            if (StartsWith5Zeroes(hash))
            {
                result[found++] = GetHexChar(hash[2]);
            }
            i++;
        }

        return new string(result);
    }

    internal string GeneratePassword2(string input, int length)
    {
        var result = new char[length];
        Array.Fill(result, '_');
        var dooridBytes = Encoding.ASCII.GetBytes(input);
        var buffer = new byte[dooridBytes.Length + 10];
        dooridBytes.CopyTo(buffer, 0);

        Span<byte> hash = stackalloc byte[16];

        int i = 0;
        int found = 0;

        while (found < length)
        {
            int numLen = WriteInt(buffer.AsSpan(dooridBytes.Length), i);
            MD5.TryHashData(buffer.AsSpan(0, dooridBytes.Length + numLen), hash, out _);

            if (StartsWith5Zeroes(hash))
            {
                int position = hash[2];
                if (position < 8 && result[position] == '_')
                {
                    result[position] = GetHexChar((byte)(hash[3] >> 4));
                    found++;
                }
            }
            i++;
        }

        return new string(result);
    }

    private static int WriteInt(Span<byte> buffer, int value)
    {
        int len = 0;
        if (value == 0)
        {
            buffer[0] = (byte)'0';
            return 1;
        }

        Span<byte> temp = stackalloc byte[10];
        while (value > 0)
        {
            temp[len++] = (byte)('0' + (value % 10));
            value /= 10;
        }

        for (int i = 0; i < len; i++)
        {
            buffer[i] = temp[len - 1 - i];
        }
        return len;
    }

    private static char GetHexChar(byte b)
    {
        return b < 10 ? (char)('0' + b) : (char)('a' + b - 10);
    }
}