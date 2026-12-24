namespace Jellyfin.Plugin.Jellio.Catalogs;

// Cinemeta keeps IMDb's episode list, so other Stremio addons recognize the series.
// Jellyfin lists a series with Jellyfin's own seasons, numbering and thumbnails, but other addons do not recognize it.
public enum EpisodeListSource
{
    Cinemeta,
    Jellyfin,
}
