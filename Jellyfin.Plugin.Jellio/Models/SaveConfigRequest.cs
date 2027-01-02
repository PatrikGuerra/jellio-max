using System;
using System.Collections.Generic;
using System.Linq;
using Jellyfin.Plugin.Jellio.Catalogs;
using Jellyfin.Plugin.JellioMax.Configuration;
using Jellyfin.Plugin.Jellio.Streams;

namespace Jellyfin.Plugin.Jellio.Models;

public class SaveConfigRequest
{
    public bool JellyseerrEnabled { get; set; }
    public string? JellyseerrUrl { get; set; }
    public string? JellyseerrApiKey { get; set; }
    public string? PublicBaseUrl { get; set; }
    public DeliveryMode DeliveryMode { get; set; }
    public MaxResolution MaxResolution { get; set; }
    public TranscodeMode VideoTranscodeMode { get; set; }
    public TranscodeMode AudioTranscodeMode { get; set; }
    public int MaxBitrateMbps { get; set; }
    public EpisodeListSource EpisodeList { get; set; }
    public bool ConvertMovTextSubtitles { get; set; } = true;
    public string? PreferredSubtitleLanguages { get; set; }
    public bool ShowAllSubtitlesWhenNoneMatch { get; set; } = true;
    public int MaxSubtitles { get; set; }
    public List<string>? SelectedLibraries { get; set; }
    public IReadOnlyList<CatalogSortOrderDto>? CatalogSortOrders { get; init; }

    public PluginConfiguration ToConfiguration() =>
        new()
        {
            JellyseerrEnabled = JellyseerrEnabled,
            JellyseerrUrl = JellyseerrUrl ?? string.Empty,
            JellyseerrApiKey = JellyseerrApiKey ?? string.Empty,
            PublicBaseUrl = PublicBaseUrl ?? string.Empty,
            DeliveryMode = DeliveryMode,
            MaxResolution = MaxResolution,
            VideoTranscodeMode = VideoTranscodeMode,
            AudioTranscodeMode = AudioTranscodeMode,
            MaxBitrateMbps = Math.Max(0, MaxBitrateMbps),
            EpisodeList = EpisodeList,
            ConvertMovTextSubtitles = ConvertMovTextSubtitles,
            PreferredSubtitleLanguages = (PreferredSubtitleLanguages ?? string.Empty).Trim(),
            ShowAllSubtitlesWhenNoneMatch = ShowAllSubtitlesWhenNoneMatch,
            MaxSubtitles = Math.Max(0, MaxSubtitles),
            SelectedLibraries = (SelectedLibraries ?? [])
                .Where(id => Guid.TryParse(id, out _))
                .Select(Guid.Parse)
                .ToList(),
            CatalogSortOrders = new((CatalogSortOrders ?? [])
                .Select(entry => new LibraryCatalogSortOrder { LibraryId = entry.LibraryId, SortOrder = entry.SortOrder })
                .ToList()),
        };
}
