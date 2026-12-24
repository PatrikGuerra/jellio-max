using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Jellyfin.Plugin.Jellio.Library;

/// <summary>
/// What IMDb says about an episode, used to find it when Jellyfin numbers it differently (specials, OVAs).
/// </summary>
/// <param name="Title">The episode title.</param>
/// <param name="Released">The air date.</param>
public readonly record struct EpisodeHint(string? Title, DateTime? Released);

public static class EpisodeMatcher
{
    /// <summary>
    /// Finds the one episode that has the hinted air date, or else the hinted title. An ambiguous match is no match.
    /// </summary>
    /// <typeparam name="T">The episode type.</typeparam>
    /// <param name="episodes">All episodes of the series.</param>
    /// <param name="name">Gets the title of an episode.</param>
    /// <param name="premiere">Gets the air date of an episode.</param>
    /// <param name="hint">The IMDb data of the wanted episode.</param>
    /// <returns>The matching episode, or null.</returns>
    public static T? Find<T>(IReadOnlyList<T> episodes, Func<T, string?> name, Func<T, DateTime?> premiere, EpisodeHint hint)
        where T : class
    {
        var candidates = episodes;
        if (hint.Released is { } released)
        {
            var sameDate = episodes.Where(episode => premiere(episode)?.Date == released.Date).ToList();
            if (sameDate.Count == 1)
            {
                return sameDate[0];
            }

            if (sameDate.Count > 1)
            {
                candidates = sameDate;
            }
        }

        if (string.IsNullOrWhiteSpace(hint.Title))
        {
            return null;
        }

        var wanted = Normalize(hint.Title);
        var sameName = candidates.Where(episode => Normalize(name(episode)) == wanted).ToList();
        return sameName.Count == 1 ? sameName[0] : null;
    }

    /// <summary>
    /// Reads one episode from the <c>videos</c> list of a Cinemeta series meta.
    /// </summary>
    /// <param name="meta">The <c>meta</c> object of the Cinemeta answer.</param>
    /// <param name="season">The IMDb season number.</param>
    /// <param name="episode">The IMDb episode number.</param>
    /// <returns>The hint, or null when the episode is not in the list.</returns>
    public static EpisodeHint? FromCinemeta(JsonElement meta, int season, int episode)
    {
        if (!meta.TryGetProperty("videos", out var videos) || videos.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        foreach (var video in videos.EnumerateArray())
        {
            if (video.TryGetProperty("season", out var s) && s.TryGetInt32(out var seasonNumber) && seasonNumber == season
                && video.TryGetProperty("episode", out var e) && e.TryGetInt32(out var episodeNumber) && episodeNumber == episode)
            {
                var title = video.TryGetProperty("name", out var n) ? n.GetString() : video.TryGetProperty("title", out var t) ? t.GetString() : null;
                DateTime? released = video.TryGetProperty("released", out var r) && r.ValueKind == JsonValueKind.String
                    && DateTime.TryParse(r.GetString(), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal, out var date)
                        ? date
                        : null;
                return new EpisodeHint(title, released);
            }
        }

        return null;
    }

    private static string Normalize(string? text) =>
        new((text ?? string.Empty).Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
}
