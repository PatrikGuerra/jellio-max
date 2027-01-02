using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using Jellyfin.Plugin.Jellio.Catalogs;
using Jellyfin.Plugin.JellioMax.Configuration;
using Jellyfin.Plugin.Jellio.Streams;

namespace Jellyfin.Plugin.Jellio.Models;

public record ConfigResponse(
    [property: JsonPropertyName("jellyseerrEnabled")] bool JellyseerrEnabled,
    [property: JsonPropertyName("jellyseerrUrl")] string JellyseerrUrl,
    [property: JsonPropertyName("jellyseerrApiKey")] string JellyseerrApiKey,
    [property: JsonPropertyName("publicBaseUrl")] string PublicBaseUrl,
    [property: JsonPropertyName("deliveryMode")] DeliveryMode DeliveryMode,
    [property: JsonPropertyName("maxResolution")] MaxResolution MaxResolution,
    [property: JsonPropertyName("videoTranscodeMode")] TranscodeMode VideoTranscodeMode,
    [property: JsonPropertyName("audioTranscodeMode")] TranscodeMode AudioTranscodeMode,
    [property: JsonPropertyName("maxBitrateMbps")] int MaxBitrateMbps,
    [property: JsonPropertyName("episodeList")] EpisodeListSource EpisodeList,
    [property: JsonPropertyName("convertMovTextSubtitles")] bool ConvertMovTextSubtitles,
    [property: JsonPropertyName("preferredSubtitleLanguages")] string PreferredSubtitleLanguages,
    [property: JsonPropertyName("showAllSubtitlesWhenNoneMatch")] bool ShowAllSubtitlesWhenNoneMatch,
    [property: JsonPropertyName("maxSubtitles")] int MaxSubtitles,
    [property: JsonPropertyName("selectedLibraries")] IReadOnlyList<Guid> SelectedLibraries,
    [property: JsonPropertyName("catalogSortOrders")] IReadOnlyList<CatalogSortOrderDto> CatalogSortOrders)
{
    public static ConfigResponse From(PluginConfiguration config) =>
        new(
            config.JellyseerrEnabled,
            config.JellyseerrUrl,
            config.JellyseerrApiKey,
            config.PublicBaseUrl,
            config.DeliveryMode,
            config.MaxResolution,
            config.VideoTranscodeMode,
            config.AudioTranscodeMode,
            config.MaxBitrateMbps,
            config.EpisodeList,
            config.ConvertMovTextSubtitles,
            config.PreferredSubtitleLanguages,
            config.ShowAllSubtitlesWhenNoneMatch,
            config.MaxSubtitles,
            config.SelectedLibraries,
            config.CatalogSortOrders.Select(stored => new CatalogSortOrderDto(stored.LibraryId, stored.SortOrder)).ToList());
}
