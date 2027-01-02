using System;
using System.Collections.Generic;
using System.Linq;

namespace Jellyfin.Plugin.Jellio.Subtitles;

/// <summary>
/// What the user wants in the subtitle list of Stremio.
/// </summary>
/// <param name="ConvertMovText">True to offer the text subtitles of MP4 files (mov_text), which Jellyfin converts to SRT.</param>
/// <param name="Languages">The preferred languages, normalized. Empty means every language.</param>
/// <param name="ShowAllWhenNoMatch">When no track has a preferred language: true offers every track, false offers none.</param>
/// <param name="MaxTracks">The most tracks to offer. Zero means no limit.</param>
internal sealed record SubtitlePreferences(bool ConvertMovText, IReadOnlyList<string> Languages, bool ShowAllWhenNoMatch, int MaxTracks)
{
    public static SubtitlePreferences Default { get; } = new(true, [], true, 0);

    /// <summary>
    /// Keeps the tracks in a preferred language, in the order of the preferences, then cuts the list to the maximum.
    /// A track keeps its place among the tracks of its own language.
    /// </summary>
    /// <typeparam name="T">The track type.</typeparam>
    /// <param name="tracks">The tracks, already in their own order of relevance.</param>
    /// <param name="languageOf">Gets the language code of a track.</param>
    /// <returns>The tracks to offer.</returns>
    public IReadOnlyList<T> Apply<T>(IReadOnlyList<T> tracks, Func<T, string> languageOf)
    {
        IEnumerable<T> chosen = tracks;
        if (Languages.Count > 0)
        {
            var preferred = Languages
                .SelectMany(language => tracks.Where(track => LanguageCodes.Normalize(languageOf(track)) == language))
                .ToList();
            chosen = preferred.Count > 0 ? preferred : ShowAllWhenNoMatch ? tracks : [];
        }

        return (MaxTracks > 0 ? chosen.Take(MaxTracks) : chosen).ToList();
    }
}
