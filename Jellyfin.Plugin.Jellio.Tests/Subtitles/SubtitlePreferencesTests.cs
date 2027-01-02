using Jellyfin.Plugin.Jellio.Subtitles;

namespace Jellyfin.Plugin.Jellio.Tests.Subtitles;

public class SubtitlePreferencesTests
{
    private sealed record Track(string Name, string Language);

    private static readonly IReadOnlyList<Track> Tracks =
    [
        new("german", "ger"),
        new("english 1", "eng"),
        new("portuguese", "por"),
        new("english 2", "eng"),
        new("french", "fre"),
    ];

    private static IEnumerable<string> Names(SubtitlePreferences preferences) =>
        preferences.Apply(Tracks, track => track.Language).Select(track => track.Name);

    [Fact]
    public void Default_OffersEveryTrackInItsOwnOrder()
    {
        Assert.Equal(["german", "english 1", "portuguese", "english 2", "french"], Names(SubtitlePreferences.Default));
    }

    [Fact]
    public void Languages_KeepOnlyThePreferredOnesInTheOrderTyped()
    {
        var preferences = SubtitlePreferences.Default with { Languages = LanguageCodes.ParseList("por, eng") };

        Assert.Equal(["portuguese", "english 1", "english 2"], Names(preferences));
    }

    [Fact]
    public void NoMatch_OffersEverythingOrNothingAsChosen()
    {
        var japanese = SubtitlePreferences.Default with { Languages = LanguageCodes.ParseList("jpn") };

        Assert.Equal(5, Names(japanese).Count());
        Assert.Empty(Names(japanese with { ShowAllWhenNoMatch = false }));
    }

    [Fact]
    public void MaxTracks_CutsTheListAfterTheOrdering()
    {
        var preferences = SubtitlePreferences.Default with { Languages = LanguageCodes.ParseList("eng,por"), MaxTracks = 2 };

        Assert.Equal(["english 1", "english 2"], Names(preferences));
    }

    [Theory]
    [InlineData("pt", "por")]
    [InlineData("pt-BR", "por")]
    [InlineData("POR", "por")]
    [InlineData("pob", "por")]
    [InlineData("en_US", "eng")]
    [InlineData("fre", "fra")]
    [InlineData("xyz", "xyz")]
    [InlineData("", "")]
    public void Normalize_GivesOneCodePerLanguage(string typed, string expected)
    {
        Assert.Equal(expected, LanguageCodes.Normalize(typed));
    }

    [Fact]
    public void ParseList_DropsEmptyPartsAndRepeats()
    {
        Assert.Equal(["por", "eng"], LanguageCodes.ParseList(" pt-BR,, por ; en "));
    }

    [Theory]
    [InlineData("mov_text", true, "Srt")]
    [InlineData("MOV_TEXT", true, "Srt")]
    [InlineData("subrip", false, "Srt")]
    [InlineData("ass", true, "Ass")]
    public void ToDeliver_KnowsMovText(string codec, bool convert, string expected)
    {
        Assert.Equal(expected, SubtitleFormats.ToDeliver(codec, convert)?.ToString());
    }

    [Fact]
    public void ToDeliver_MovTextOffSkipsItAndUnknownCodecsStayOut()
    {
        Assert.Null(SubtitleFormats.ToDeliver("mov_text", convertMovText: false));
        Assert.Null(SubtitleFormats.ToDeliver("hdmv_pgs_subtitle"));
    }
}
