using System;

namespace Jellyfin.Plugin.Jellio.Library;

public static class EpisodeNumbers
{
    /// <summary>
    /// Gets whether an episode file covers an episode number. A file that holds several episodes, such as "Episodes 2-3", has a first and a last number.
    /// </summary>
    /// <param name="first">The first episode number of the file.</param>
    /// <param name="last">The last episode number of the file, or null when the file holds one episode.</param>
    /// <param name="wanted">The episode number that was asked for.</param>
    /// <returns>True when the wanted number is between the first and the last number.</returns>
    public static bool Covers(int? first, int? last, int wanted) =>
        first is { } start && wanted >= start && wanted <= Math.Max(start, last ?? start);
}
