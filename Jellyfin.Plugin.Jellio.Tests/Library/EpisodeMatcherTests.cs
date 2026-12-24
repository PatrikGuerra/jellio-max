using System.Text.Json;
using Jellyfin.Plugin.Jellio.Library;

namespace Jellyfin.Plugin.Jellio.Tests.Library;

public class EpisodeMatcherTests
{
    private sealed record Episode(string Name, DateTime? Premiere);

    private static readonly IReadOnlyList<Episode> Episodes =
    [
        new("Pilot", new DateTime(2020, 1, 1)),
        new("OVA: The Beach", new DateTime(2020, 6, 5)),
        new("Recap", new DateTime(2020, 6, 5)),
    ];

    private static Episode? Find(EpisodeHint hint) => EpisodeMatcher.Find(Episodes, e => e.Name, e => e.Premiere, hint);

    [Fact]
    public void Find_UniqueAirDate_ReturnsThatEpisode()
    {
        Assert.Equal("Pilot", Find(new EpisodeHint("Something else", new DateTime(2020, 1, 1, 18, 0, 0)))?.Name);
    }

    [Fact]
    public void Find_SharedAirDate_IsDecidedByTheTitle()
    {
        Assert.Equal("OVA: The Beach", Find(new EpisodeHint("ova the beach", new DateTime(2020, 6, 5)))?.Name);
    }

    [Fact]
    public void Find_SharedAirDateWithoutTitle_IsAmbiguousSoNoMatch()
    {
        Assert.Null(Find(new EpisodeHint(null, new DateTime(2020, 6, 5))));
    }

    [Fact]
    public void Find_NoDate_FallsBackToTheTitle()
    {
        Assert.Equal("Recap", Find(new EpisodeHint("RECAP", null))?.Name);
    }

    [Fact]
    public void Find_NothingMatches_ReturnsNull()
    {
        Assert.Null(Find(new EpisodeHint("Unknown", new DateTime(2019, 1, 1))));
    }

    [Fact]
    public void FromCinemeta_ReadsTheTitleAndDateOfTheEpisode()
    {
        using var document = JsonDocument.Parse("""{"videos":[{"season":1,"episode":13,"name":"The Beach","released":"2020-06-05T00:00:00.000Z"},{"season":1,"episode":1,"name":"Pilot"}]}""");

        var hint = EpisodeMatcher.FromCinemeta(document.RootElement, season: 1, episode: 13);

        Assert.Equal(new EpisodeHint("The Beach", new DateTime(2020, 6, 5, 0, 0, 0, DateTimeKind.Utc)), hint);
        Assert.Null(EpisodeMatcher.FromCinemeta(document.RootElement, season: 2, episode: 1));
    }
}
