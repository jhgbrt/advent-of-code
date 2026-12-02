namespace Net.Code.AdventOfCode.Toolkit.Core;

using HtmlAgilityPack;

record PostAnswerResult(string html)
{
    public string GetResponse()
    {
        var document = new HtmlDocument();
        document.LoadHtml(html);
        var article = document.DocumentNode.SelectSingleNode("//article");
        return (article ?? document.DocumentNode).InnerText;
    }
}
