using Jellyfin.Plugin.Jellio.Helpers;

namespace Jellyfin.Plugin.Jellio.Tests.Helpers;

public class PlainTextTests
{
    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData("Plain text stays.", "Plain text stays.")]
    [InlineData("<p>One</p><p>Two</p>", "One\nTwo")]
    [InlineData("Line<br />break &amp; <b>bold</b>", "Line\nbreak & bold")]
    [InlineData("a<br><br><br><br>b", "a\n\nb")]
    public void FromHtml_ReturnsTheTextWithoutMarkup(string? html, string? expected)
    {
        Assert.Equal(expected, PlainText.FromHtml(html));
    }
}
