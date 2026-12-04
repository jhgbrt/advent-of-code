using System.Runtime.CompilerServices;

namespace AdventOfCode;

// For tests that read the real puzzle input. input.txt is not committed, so these tests
// are skipped on a machine where it was not downloaded (e.g. a fresh clone).

internal sealed class InputFactAttribute : FactAttribute
{
    public InputFactAttribute([CallerFilePath] string path = "")
    {
        if (InputFile.IsMissing(path)) Skip = InputFile.SkipReason;
    }
}

internal sealed class InputTheoryAttribute : TheoryAttribute
{
    public InputTheoryAttribute([CallerFilePath] string path = "")
    {
        if (InputFile.IsMissing(path)) Skip = InputFile.SkipReason;
    }
}

file static class InputFile
{
    public const string SkipReason = "input.txt not found";
    public static bool IsMissing(string path) =>
        !File.Exists(Path.Combine(Path.GetDirectoryName(path) ?? "", "input.txt"));
}
