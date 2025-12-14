using System.Security.Cryptography;

namespace AdventOfCode.Year2016.Day05;

public class AoC201605
{
    public static string input = "ugkcyxxp";

    public object Part1() => new Cracker().GeneratePassword1(input, 8);
    public object Part2() => new Cracker().GeneratePassword2(input, 8);
}

class Cracker
{
    public bool StartsWith5Zeroes(ReadOnlySpan<byte> hash) => hash[0] == 0 && hash[1] == 0 && hash[2] < 16;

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