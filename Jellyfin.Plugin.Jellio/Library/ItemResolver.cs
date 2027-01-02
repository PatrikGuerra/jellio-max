using System;
using System.Collections.Generic;
using System.Linq;
using Jellyfin.Data.Enums;
using Jellyfin.Database.Implementations.Entities;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.Jellio.Library;

public sealed class ItemResolver(ILibraryManager libraryManager)
{
    public IReadOnlyList<BaseItem> Resolve(User user, LibraryItemId id)
    {
        var item = libraryManager.GetItemById<BaseItem>(id.Value, user.Id);
        return item is null ? [] : [item];
    }

    public IReadOnlyList<BaseItem> Resolve(User user, ImdbMovieId id) =>
        libraryManager.GetItemList(new InternalItemsQuery(user)
        {
            HasAnyProviderId = new Dictionary<string, string> { [MetadataProvider.Imdb.ToString()] = id.Value },
            IncludeItemTypes = [BaseItemKind.Movie],
        });

    public IReadOnlyList<BaseItem> Resolve(User user, ImdbEpisodeId id)
    {
        var seriesIds = SeriesIds(user, id);

        // An empty AncestorIds filter matches the episodes of every series. Without this return, a series that is not in the library would find the same episode of every series.
        if (seriesIds.Length == 0)
        {
            return [];
        }

        var exact = libraryManager.GetItemList(new InternalItemsQuery(user)
        {
            IncludeItemTypes = [BaseItemKind.Episode],
            AncestorIds = seriesIds,
            ParentIndexNumber = id.Season,
            IndexNumber = id.Episode,
        });
        if (exact.Count > 0)
        {
            return exact;
        }

        // A file such as "Episodes 2-3" is stored as episode 2 that ends at 3, so episode 3 only matches inside that range.
        return libraryManager
            .GetItemList(new InternalItemsQuery(user)
            {
                IncludeItemTypes = [BaseItemKind.Episode],
                AncestorIds = seriesIds,
                ParentIndexNumber = id.Season,
            })
            .OfType<Episode>()
            .Where(episode => EpisodeNumbers.Covers(episode.IndexNumber, episode.IndexNumberEnd, id.Episode))
            .ToList<BaseItem>();
    }

    /// <summary>
    /// Finds an episode that Jellyfin numbers differently from IMDb, by the air date or the title that IMDb gives it.
    /// </summary>
    /// <param name="user">The user whose library is searched.</param>
    /// <param name="id">The IMDb episode.</param>
    /// <param name="hint">The IMDb air date and title of the episode.</param>
    /// <returns>The episode, or nothing when no single episode matches.</returns>
    public IReadOnlyList<BaseItem> ResolveByHint(User user, ImdbEpisodeId id, EpisodeHint hint)
    {
        var seriesIds = SeriesIds(user, id);
        if (seriesIds.Length == 0)
        {
            return [];
        }

        var episodes = libraryManager.GetItemList(new InternalItemsQuery(user)
        {
            IncludeItemTypes = [BaseItemKind.Episode],
            AncestorIds = seriesIds,
        });

        return EpisodeMatcher.Find(episodes, episode => episode.Name, episode => episode.PremiereDate, hint) is { } match ? [match] : [];
    }

    private Guid[] SeriesIds(User user, ImdbEpisodeId id) =>
        libraryManager
            .GetItemList(new InternalItemsQuery(user)
            {
                IncludeItemTypes = [BaseItemKind.Series],
                HasAnyProviderId = new Dictionary<string, string> { [MetadataProvider.Imdb.ToString()] = id.SeriesImdbId },
            })
            .Select(series => series.Id)
            .ToArray();
}
