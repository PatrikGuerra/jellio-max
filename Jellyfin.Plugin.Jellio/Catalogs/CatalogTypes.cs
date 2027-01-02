using System.Collections.Generic;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.Jellio.Models;

namespace Jellyfin.Plugin.Jellio.Catalogs;

/// <summary>
/// Tells which Stremio catalogs a Jellyfin library gives. A library without a content type holds movies and series together.
/// </summary>
internal static class CatalogTypes
{
    public static bool IsCatalogLibrary(CollectionType? collectionType) =>
        collectionType is null or CollectionType.movies or CollectionType.tvshows;

    public static IReadOnlyList<StremioType> For(CollectionType? collectionType) => collectionType switch
    {
        CollectionType.movies => [StremioType.Movie],
        CollectionType.tvshows => [StremioType.Series],
        null => [StremioType.Movie, StremioType.Series],
        _ => [],
    };

    public static BaseItemKind ItemKind(StremioType stremioType) =>
        stremioType == StremioType.Movie ? BaseItemKind.Movie : BaseItemKind.Series;
}
