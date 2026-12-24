using System.Net;
using System.Text.RegularExpressions;

namespace Jellyfin.Plugin.Jellio.Helpers;

/// <summary>
/// Turns the HTML in a Jellyfin overview into the plain text that Stremio shows.
/// </summary>
public static partial class PlainText
{
    public static string? FromHtml(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return html;
        }

        var withLineBreaks = LineBreakTag().Replace(html, "\n");
        var withoutTags = AnyTag().Replace(withLineBreaks, string.Empty);
        return TooManyBlankLines().Replace(WebUtility.HtmlDecode(withoutTags), "\n\n").Trim();
    }

    [GeneratedRegex(@"<\s*(?:br\s*/?|/p)\s*>", RegexOptions.IgnoreCase)]
    private static partial Regex LineBreakTag();

    [GeneratedRegex("<[^>]*>")]
    private static partial Regex AnyTag();

    [GeneratedRegex(@"\n{3,}")]
    private static partial Regex TooManyBlankLines();
}
