using System;
using Jellyfin.Plugin.Jellio.Catalogs;

// Own namespace: Jellyfin caches its XML serializer by type name, so a name shared with Jellio++ breaks both plugins.
namespace Jellyfin.Plugin.JellioMax.Configuration;

public class LibraryCatalogSortOrder
{
    public Guid LibraryId { get; set; }

    public CatalogSortOrder SortOrder { get; set; }
}
