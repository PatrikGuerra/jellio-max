using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Jellyfin.Plugin.Jellio.Catalogs;
using Jellyfin.Plugin.Jellio.Streams;
using Jellyfin.Plugin.Jellio.Subtitles;
using MediaBrowser.Model.Plugins;

// Own namespace: Jellyfin caches its XML serializer by type name, so a name shared with Jellio++ breaks both plugins.
namespace Jellyfin.Plugin.JellioMax.Configuration;

public class PluginConfiguration : BasePluginConfiguration
{
    public bool JellyseerrEnabled { get; set; } = false;
    public string JellyseerrUrl { get; set; } = string.Empty;
    public string JellyseerrApiKey { get; set; } = string.Empty;
    public string PublicBaseUrl { get; set; } = string.Empty;

    // The original file stream is opt-in: some devices cannot play every original file (#12).
    public DeliveryMode DeliveryMode { get; set; } = DeliveryMode.HlsOnly;
    public MaxResolution MaxResolution { get; set; } = MaxResolution.Original;
    public TranscodeMode VideoTranscodeMode { get; set; } = TranscodeMode.Adaptive;
    public TranscodeMode AudioTranscodeMode { get; set; } = TranscodeMode.Adaptive;
    public int MaxBitrateMbps { get; set; } = 0;
    public EpisodeListSource EpisodeList { get; set; } = EpisodeListSource.Cinemeta;
    public bool ConvertMovTextSubtitles { get; set; } = true;
    public string PreferredSubtitleLanguages { get; set; } = string.Empty;
    public bool ShowAllSubtitlesWhenNoneMatch { get; set; } = true;
    public int MaxSubtitles { get; set; } = 0;
    public List<Guid> SelectedLibraries { get; set; } = new();
    public Collection<LibraryCatalogSortOrder> CatalogSortOrders { get; init; } = [];

    public TranscodePolicy ToTranscodePolicy() => new(VideoTranscodeMode, AudioTranscodeMode, MaxBitrateMbps);

    internal SubtitlePreferences ToSubtitlePreferences() =>
        new(ConvertMovTextSubtitles, LanguageCodes.ParseList(PreferredSubtitleLanguages), ShowAllSubtitlesWhenNoneMatch, Math.Max(0, MaxSubtitles));
}
