using Jellyfin.Data.Enums;
using Jellyfin.Plugin.Jellio.Catalogs;
using Jellyfin.Plugin.Jellio.Models;

namespace Jellyfin.Plugin.Jellio.Tests.Catalogs;

public class CatalogTypesTests
{
    [Fact]
    public void For_MoviesLibrary_GivesOneMovieCatalog()
    {
        Assert.Equal([StremioType.Movie], CatalogTypes.For(CollectionType.movies));
    }

    [Fact]
    public void For_TvLibrary_GivesOneSeriesCatalog()
    {
        Assert.Equal([StremioType.Series], CatalogTypes.For(CollectionType.tvshows));
    }

    [Fact]
    public void For_MixedLibrary_GivesBothCatalogs()
    {
        Assert.Equal([StremioType.Movie, StremioType.Series], CatalogTypes.For(null));
    }

    [Theory]
    [InlineData(CollectionType.music)]
    [InlineData(CollectionType.homevideos)]
    [InlineData(CollectionType.books)]
    public void For_OtherLibrary_GivesNoCatalog(CollectionType collectionType)
    {
        Assert.Empty(CatalogTypes.For(collectionType));
        Assert.False(CatalogTypes.IsCatalogLibrary(collectionType));
    }

    [Fact]
    public void IsCatalogLibrary_AcceptsMovieTvAndMixed()
    {
        Assert.True(CatalogTypes.IsCatalogLibrary(CollectionType.movies));
        Assert.True(CatalogTypes.IsCatalogLibrary(CollectionType.tvshows));
        Assert.True(CatalogTypes.IsCatalogLibrary(null));
    }

    [Fact]
    public void ItemKind_FollowsTheCatalogType()
    {
        Assert.Equal(BaseItemKind.Movie, CatalogTypes.ItemKind(StremioType.Movie));
        Assert.Equal(BaseItemKind.Series, CatalogTypes.ItemKind(StremioType.Series));
    }
}
