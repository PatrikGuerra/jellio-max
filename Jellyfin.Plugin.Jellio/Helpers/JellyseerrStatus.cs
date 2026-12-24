using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Jellyfin.Plugin.Jellio.Helpers;

/// <summary>
/// Reads the state of a movie or a series in Jellyseerr, so the stream list can say what happened to a request.
/// </summary>
public static class JellyseerrStatus
{
    // Jellyseerr's media status: 1 unknown, 2 pending, 3 processing, 4 partially available, 5 available.
    private const int Pending = 2;
    private const int Available = 5;

    private static readonly TimeSpan TmdbIdLifetime = TimeSpan.FromHours(24);
    private static readonly ConcurrentDictionary<string, (int TmdbId, DateTime Stored)> TmdbIds = new();

    /// <summary>
    /// Gets whether a request already exists, in which case another request must not be sent.
    /// </summary>
    /// <param name="mediaStatus">The Jellyseerr media status, or null when Jellyseerr does not know the media.</param>
    /// <returns>True when the media is pending, processing or (partially) available.</returns>
    public static bool IsRequested(int? mediaStatus) => mediaStatus is >= Pending and <= Available;

    public static (string Name, string Description) Describe(int? mediaStatus) => mediaStatus switch
    {
        2 => ("⏳ Requested", "Waiting for the download to start"),
        3 => ("🔄 Downloading", "Tap to refresh"),
        4 => ("✅ Partly available", "Some episodes are ready and Jellyfin is still scanning"),
        5 => ("✅ Available", "Downloaded, waiting for the Jellyfin library scan"),
        _ => ("📥 Request via Jellyseerr", "Click to send request to Jellyseerr"),
    };

    public static int? ParseMediaStatus(JsonElement detail) =>
        detail.TryGetProperty("mediaInfo", out var mediaInfo)
        && mediaInfo.ValueKind == JsonValueKind.Object
        && mediaInfo.TryGetProperty("status", out var status)
        && status.TryGetInt32(out var value)
            ? value
            : null;

    public static HttpClient CreateClient(string baseUrl, string? apiKey)
    {
        var client = new HttpClient { BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"), Timeout = TimeSpan.FromSeconds(10) };
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
        }

        return client;
    }

    /// <summary>
    /// Gets the Jellyseerr media status of a movie or series ("movie" or "tv"), or null when it is unknown or Jellyseerr does not answer.
    /// </summary>
    /// <param name="client">The client of the Jellyseerr server.</param>
    /// <param name="type">The media type, "movie" or "tv".</param>
    /// <param name="tmdbId">The TMDB id of the media.</param>
    /// <returns>The media status, or null.</returns>
    public static async Task<int?> GetMediaStatusAsync(HttpClient client, string type, int tmdbId)
    {
        try
        {
            var path = string.Equals(type, "tv", StringComparison.OrdinalIgnoreCase) ? "tv" : "movie";
            using var response = await client.GetAsync($"api/v1/{path}/{tmdbId.ToString(CultureInfo.InvariantCulture)}").ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync().ConfigureAwait(false)).ConfigureAwait(false);
            return ParseMediaStatus(document.RootElement);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            LogBuffer.AddLog($"[Jellyseerr] Status check failed: {ex.Message}", LogLevel.Warning);
            return null;
        }
    }

    /// <summary>
    /// Finds the TMDB id of a title through Jellyseerr's search. The answer is kept for 24 hours per IMDb id.
    /// </summary>
    /// <param name="client">The client of the Jellyseerr server.</param>
    /// <param name="type">The media type, "movie" or "tv".</param>
    /// <param name="imdbId">The IMDb id, the cache key.</param>
    /// <param name="title">The title to search for.</param>
    /// <returns>The TMDB id, or null when the search finds nothing or fails.</returns>
    public static async Task<int?> FindTmdbIdAsync(HttpClient client, string type, string imdbId, string title)
    {
        var key = $"{type}:{imdbId}";
        if (TmdbIds.TryGetValue(key, out var cached) && DateTime.UtcNow - cached.Stored < TmdbIdLifetime)
        {
            return cached.TmdbId;
        }

        try
        {
            using var response = await client.GetAsync($"api/v1/search?query={Uri.EscapeDataString(title)}").ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync().ConfigureAwait(false)).ConfigureAwait(false);
            if (!document.RootElement.TryGetProperty("results", out var results) || results.ValueKind != JsonValueKind.Array)
            {
                return null;
            }

            foreach (var result in results.EnumerateArray())
            {
                var mediaType = result.TryGetProperty("mediaType", out var mt) ? mt.GetString() : null;
                if (string.Equals(mediaType, type, StringComparison.OrdinalIgnoreCase)
                    && result.TryGetProperty("id", out var id)
                    && id.TryGetInt32(out var tmdbId))
                {
                    TmdbIds[key] = (tmdbId, DateTime.UtcNow);
                    return tmdbId;
                }
            }

            return null;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            LogBuffer.AddLog($"[Jellyseerr] Search failed: {ex.Message}", LogLevel.Warning);
            return null;
        }
    }
}
