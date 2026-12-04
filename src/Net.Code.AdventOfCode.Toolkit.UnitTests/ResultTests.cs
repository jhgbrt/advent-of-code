using Net.Code.AdventOfCode.Toolkit.Core;

using Xunit;

namespace Net.Code.AdventOfCode.Toolkit.UnitTests;

public class ResultTests
{
    [Fact]
    public void NotRun_WithPostedAnswer_StaysNotRun()
    {
        Assert.Equal(ResultStatus.NotRun, Result.NotRun.Verify("answer").Status);
    }

    [Fact]
    public void NotImplemented_WithPostedAnswer_IsAnsweredButNotImplemented()
    {
        Assert.Equal(ResultStatus.AnsweredButNotImplemented, Result.Empty.Verify("answer").Status);
    }

    [Fact]
    public void DayResult_NotRun_HasNotRunParts()
    {
        var result = DayResult.NotRun(new(2019, 21));
        Assert.Equal(ResultStatus.NotRun, result.Part1.Status);
        Assert.Equal(ResultStatus.NotRun, result.Part2.Status);
    }
}
