namespace Net.Code.AdventOfCode.Toolkit.Core;

using HtmlAgilityPack;

using System.Text.RegularExpressions;

partial record LeaderboardHtml(string html)
{
    public IEnumerable<(int id, string description)> GetLeaderboards()
    {
        var document = new HtmlDocument();
        document.LoadHtml(html);


        var id =
            from a in document.DocumentNode.SelectNodes("//a") ?? Enumerable.Empty<HtmlNode>()
            where a.InnerText == "[View]"
            let href = a.GetAttributeValue("href", string.Empty)
            let match = LeaderboardRegex().Match(href)
            where match.Success
            let description = a.ParentNode?.Name == "div" 
            ? a.ParentNode.InnerText.Trim() 
            : "Your own private leaderboard"
            select (int.Parse(match.Groups["id"].Value), description)
            ;

        return id;
    }

    [GeneratedRegex("/\\d+/leaderboard/private/view/(?<id>\\d+)")]
    private static partial Regex LeaderboardRegex();
}
