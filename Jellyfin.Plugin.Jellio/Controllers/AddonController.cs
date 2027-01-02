using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Mime;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Plugin.Jellio.Authentication;
using Jellyfin.Plugin.Jellio.Catalogs;
using Jellyfin.Plugin.Jellio.Helpers;
using Jellyfin.Plugin.Jellio.Library;
using Jellyfin.Plugin.Jellio.Models;
using Jellyfin.Plugin.Jellio.Streams;
using MediaBrowser.Controller.Dto;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Dto;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Querying;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.Jellio.Controllers;

[ApiController]
[ConfigAuthorize]
[Route("jelliomax/{config}")]
[Produces(MediaTypeNames.Application.Json)]
public class AddonController : ControllerBase
{
    private static readonly string PluginVersion =
        Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "0.0.0";

    private readonly IUserManager _userManager;
    private readonly IUserViewManager _userViewManager;
    private readonly IDtoService _dtoService;
    private readonly ILibraryManager _libraryManager;
    private readonly ItemResolver _itemResolver;
    private static readonly HttpClient _httpClient = new();

    public AddonController(
        IUserManager userManager,
        IUserViewManager userViewManager,
        IDtoService dtoService,
        ILibraryManager libraryManager,
        ItemResolver itemResolver
    )
    {
        _userManager = userManager;
        _userViewManager = userViewManager;
        _dtoService = dtoService;
        _libraryManager = libraryManager;
        _itemResolver = itemResolver;
    }

    private async Task<string?> GetTitleFromCinemeta(string imdbId, string type)
    {
        try
        {
            var stremioType = type == "movie" ? "movie" : "series";
            var response = await _httpClient.GetAsync($"https://v3-cinemeta.strem.io/meta/{stremioType}/tt{imdbId}.json").ConfigureAwait(false);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
                using var doc = await JsonDocument.ParseAsync(content).ConfigureAwait(false);
                if (doc.RootElement.TryGetProperty("meta", out var meta) &&
                    meta.TryGetProperty("name", out var name))
                {
                    return name.GetString();
                }
            }
        }
        catch
        {
            // If Cinemeta fails, we'll just return null
        }

        return null;
    }

    private static async Task<EpisodeHint?> GetEpisodeHintFromCinemeta(string imdbId, int season, int episode)
    {
        try
        {
            using var response = await _httpClient.GetAsync($"https://v3-cinemeta.strem.io/meta/series/tt{imdbId}.json").ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync().ConfigureAwait(false)).ConfigureAwait(false);
            return doc.RootElement.TryGetProperty("meta", out var meta) ? EpisodeMatcher.FromCinemeta(meta, season, episode) : null;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            LogBuffer.AddLog($"[Stream] Cinemeta episode lookup failed: {ex.Message}", LogLevel.Warning);
            return null;
        }
    }

    private string GetBaseUrl(string? overrideBaseUrl = null) => JellyfinBaseUrl.Of(Request, overrideBaseUrl);

    private static MetaDto MapToMeta(
        BaseItemDto dto,
        StremioType stremioType,
        string baseUrl,
        bool includeDetails = false,
        bool useJellyfinEpisodeList = false
    )
    {
        string? releaseInfo = null;
        if (dto.PremiereDate.HasValue)
        {
            var premiereYear = dto.PremiereDate.Value.Year.ToString(CultureInfo.InvariantCulture);
            releaseInfo = premiereYear;
            if (stremioType == StremioType.Series)
            {
                releaseInfo += "-";
                if (dto.Status != "Continuing" && dto.EndDate.HasValue)
                {
                    var endYear = dto.EndDate.Value.Year.ToString(CultureInfo.InvariantCulture);
                    if (premiereYear != endYear)
                    {
                        releaseInfo += endYear;
                    }
                }
            }
        }

        var meta = new MetaDto
        {
            Id = dto.ProviderIds.TryGetValue("Imdb", out var idVal) && !(useJellyfinEpisodeList && stremioType == StremioType.Series) ? idVal : $"jelliomax:{dto.Id}",
            Type = stremioType.ToString().ToLower(CultureInfo.InvariantCulture),
            Name = dto.Name,
            Poster = $"{baseUrl}/Items/{dto.Id}/Images/Primary",
            PosterShape = "poster",
            Genres = dto.Genres,
            Description = PlainText.FromHtml(dto.Overview),
            Logo = dto.ImageTags.ContainsKey(ImageType.Logo)
                ? $"{baseUrl}/Items/{dto.Id}/Images/Logo"
                : null,
            Background = dto.BackdropImageTags.Length != 0
                ? $"{baseUrl}/Items/{dto.Id}/Images/Backdrop/0"
                : null,
            ImdbRating = dto.CommunityRating?.ToString("F1", CultureInfo.InvariantCulture),
            ReleaseInfo = releaseInfo,
        };

        if (includeDetails)
        {
            meta.Runtime =
                dto.RunTimeTicks.HasValue && dto.RunTimeTicks.Value != 0
                    ? $"{dto.RunTimeTicks.Value / 600000000} min"
                    : null;
            meta.Released = dto.PremiereDate?.ToString("o");
        }

        return meta;
    }

    private OkObjectResult GetStreamsResult(User user, IReadOnlyList<BaseItem> items, string authToken, string? publicBaseUrl = null)
    {
        LogBuffer.AddLog($"[Stream] Processing {items.Count} item(s) for user {user.Username}", LogLevel.Info);
        var baseUrl = GetBaseUrl(publicBaseUrl);
        LogBuffer.AddLog($"[Stream] Base URL: {baseUrl}", LogLevel.Info);
        var dtoOptions = new DtoOptions(true);
        var dtos = _dtoService.GetBaseItemDtos(items, dtoOptions, user);
        LogBuffer.AddLog($"[Stream] Got {dtos.Count} DTO(s)", LogLevel.Info);

        var streams = dtos.SelectMany(dto =>
        {
            var mediaSourceCount = dto.MediaSources?.Length ?? 0;
            LogBuffer.AddLog($"[Stream] Processing DTO: {dto.Name} (Id: {dto.Id}, MediaSources: {mediaSourceCount})", LogLevel.Info);
            if (dto.MediaSources == null)
            {
                return Enumerable.Empty<StreamDto>();
            }

            var mediaSources = dto.MediaSources.ToList();
            var isMultiMediaSource = mediaSources.Count > 1;

            return mediaSources.SelectMany(source =>
            {
                string DescribeEntry(AudioTrackChoice? audioTrack)
                {
                    if (audioTrack is null)
                    {
                        return source.Name;
                    }

                    return isMultiMediaSource ? $"{audioTrack.Label} · {source.Name}" : audioTrack.Label;
                }

                StreamDto BuildEntry(EntryStreams entry)
                {
                    var streamUrl = $"{baseUrl}/Videos/{dto.Id}/master.m3u8{QueryString.Create(HlsStreamQuery.For(entry, source.Id, authToken, Plugin.Instance?.Configuration.MaxResolution ?? MaxResolution.Original, Plugin.Instance?.Configuration.ToTranscodePolicy()))}";
                    LogBuffer.AddLog($"[Stream] Generated stream for {dto.Name} ({dto.Id}): {source.Name} - container: {SegmentContainerSelection.For(entry, Plugin.Instance?.Configuration.ToTranscodePolicy())} - URL: {streamUrl}", LogLevel.Info);
                    return new StreamDto
                    {
                        Url = streamUrl,
                        Name = "Jellio Max",
                        Description = DescribeEntry(entry.AudioTrack),
                        BehaviorHints = new BehaviorHintsDto
                        {
                            Filename = string.IsNullOrEmpty(source.Path) ? null : Path.GetFileName(source.Path),
                            VideoSize = source.Size,
                            VideoHash = OpenSubtitlesHash.ComputeFromPath(source.Path),
                            NotWebReady = true,
                        },
                    };
                }

                StreamDto BuildOriginalFileEntry()
                {
                    var streamUrl = $"{baseUrl}/Videos/{dto.Id}/stream{QueryString.Create(OriginalFileStreamQuery.For(source.Id, authToken))}";
                    LogBuffer.AddLog($"[Stream] Generated original file stream for {dto.Name} ({dto.Id}): {source.Name}", LogLevel.Info);
                    return new StreamDto
                    {
                        Url = streamUrl,
                        Name = "Jellio Max",
                        Description = StreamLabelFormatter.OriginalFile(source, isMultiMediaSource),
                        BehaviorHints = new BehaviorHintsDto
                        {
                            Filename = string.IsNullOrEmpty(source.Path) ? null : Path.GetFileName(source.Path),
                            VideoSize = source.Size,
                            VideoHash = OpenSubtitlesHash.ComputeFromPath(source.Path),
                            NotWebReady = true,
                        },
                    };
                }

                var entries = EntryStreams.ForSource(source);
                var mode = Plugin.Instance?.Configuration.DeliveryMode ?? DeliveryMode.HlsOnly;
                LogBuffer.AddLog($"[Stream] Source \"{source.Name}\": {entries.Count} stream entry(ies), delivery mode {mode}, video {entries.FirstOrDefault()?.Video?.Codec ?? "none"} {entries.FirstOrDefault()?.Video?.VideoRangeType}", LogLevel.Info);
                var hlsEntries = mode == DeliveryMode.DirectOnly ? Enumerable.Empty<StreamDto>() : entries.Select(BuildEntry);
                return mode == DeliveryMode.HlsOnly ? hlsEntries : hlsEntries.Prepend(BuildOriginalFileEntry());
            });
        }).ToList();

        LogBuffer.AddLog($"[Stream] Returning {streams.Count} stream(s)", LogLevel.Info);
        return Ok(new { streams });
    }

    [HttpGet("manifest.json")]
    public IActionResult GetManifest([ConfigFromBase64Json] ConfigModel config, [AuthenticatedUser] User user)
    {
        var userLibraries = LibraryHelper.GetUserLibraries(user.Id, _userManager, _userViewManager, _dtoService);
        userLibraries = Array.FindAll(userLibraries, l => config.LibrariesGuids.Contains(l.Id));
        if (userLibraries.Length != config.LibrariesGuids.Count)
        {
            return NotFound();
        }

        // A library with both movies and series gives two catalogs with the same id and a different type, which Stremio accepts.
        var catalogs = userLibraries.SelectMany(lib => CatalogTypes.For(lib.CollectionType).Select(catalogType => new
        {
            type = catalogType.ToString().ToLowerInvariant(),
            id = lib.Id.ToString(),
            name = $"{lib.Name} | {config.ServerName}",
            extra = new[]
            {
                new { name = "skip", isRequired = false },
                new { name = "search", isRequired = false },
            },
        }));

        var catalogNames = userLibraries.Select(l => l.Name).ToList();
        var descriptionText = $"Play movies and series from {config.ServerName}: {string.Join(", ", catalogNames)}";
        var manifest = new
        {
            id = "com.stremio.jelliomax",
            version = PluginVersion,
            name = "Jellio Max",
            description = descriptionText,
            resources = new object[]
            {
                "catalog",
                "stream",
                new
                {
                    name = "meta",
                    types = new[] { "movie", "series" },
                    idPrefixes = new[] { "jelliomax" },
                },
                new
                {
                    name = "subtitles",
                    types = new[] { "movie", "series" },
                    idPrefixes = new[] { "tt", "jelliomax" },
                },
            },
            types = new[] { "movie", "series" },
            idPrefixes = new[] { "tt", "jelliomax" },
            contactEmail = "support@jellio.stream",
            behaviorHints = new { configurable = true },
            catalogs,
        };

        return Ok(manifest);
    }

    [HttpGet("catalog/{stremioType}/{catalogId:guid}/{extra}.json")]
    [HttpGet("catalog/{stremioType}/{catalogId:guid}.json")]
    public IActionResult GetCatalog(
        [ConfigFromBase64Json] ConfigModel config,
        [AuthenticatedUser] User user,
        StremioType stremioType,
        Guid catalogId,
        string? extra = null
    )
    {
        var userLibraries = LibraryHelper.GetUserLibraries(user.Id, _userManager, _userViewManager, _dtoService);
        var catalogLibrary = Array.Find(userLibraries, l => l.Id == catalogId);
        if (catalogLibrary == null || !CatalogTypes.For(catalogLibrary.CollectionType).Contains(stremioType))
        {
            return NotFound();
        }

        var item = _libraryManager.GetParentItem(catalogLibrary.Id, user.Id);
        if (item is not Folder folder)
        {
            folder = _libraryManager.GetUserRootFolder();
        }

        var extras =
            extra
                ?.Split('&')
                .Select(e => e.Split('='))
                .Where(parts => parts.Length == 2)
                .ToDictionary(parts => parts[0], parts => parts[1])
            ?? new Dictionary<string, string>();

        int startIndex =
            extras.TryGetValue("skip", out var skipValue)
            && int.TryParse(skipValue, out var parsedSkip)
                ? parsedSkip
                : 0;
        extras.TryGetValue("search", out var searchTerm);

        var dtoOptions = new DtoOptions
        {
            Fields = [ItemFields.ProviderIds, ItemFields.Overview, ItemFields.Genres],
        };

        var query = new InternalItemsQuery(user)
        {
            Recursive = true, // need this for search to work
            IncludeItemTypes = [CatalogTypes.ItemKind(stremioType)],
            Limit = 100,
            StartIndex = startIndex,
            OrderBy = CatalogOrdering.For(config.CatalogSortOrders.GetValueOrDefault(catalogId, CatalogSortOrder.Name), stremioType),
            SearchTerm = searchTerm,
            ParentId = catalogLibrary.Id,
            DtoOptions = dtoOptions,
        };
        var result = folder.GetItems(query);
        var dtos = _dtoService.GetBaseItemDtos(result.Items, dtoOptions, user);
        var baseUrl = GetBaseUrl(config.PublicBaseUrl);
        var metas = dtos.Select(dto => MapToMeta(dto, stremioType, baseUrl, useJellyfinEpisodeList: Plugin.Instance?.Configuration.EpisodeList == EpisodeListSource.Jellyfin));

        return Ok(new { metas });
    }

    [HttpGet("meta/{stremioType}/jelliomax:{mediaId:guid}.json")]
    public IActionResult GetMeta(
        [ConfigFromBase64Json] ConfigModel config,
        [AuthenticatedUser] User user,
        StremioType stremioType,
        Guid mediaId
    )
    {
        var item = _libraryManager.GetItemById<BaseItem>(mediaId, user.Id);
        if (item == null)
        {
            return NotFound();
        }

        var dtoOptions = new DtoOptions
        {
            Fields = [ItemFields.ProviderIds, ItemFields.Overview, ItemFields.Genres],
        };
        var dto = _dtoService.GetBaseItemDto(item, dtoOptions, user);
        var baseUrl = GetBaseUrl(config.PublicBaseUrl);
        var meta = MapToMeta(dto, stremioType, baseUrl, includeDetails: true, useJellyfinEpisodeList: Plugin.Instance?.Configuration.EpisodeList == EpisodeListSource.Jellyfin);

        if (stremioType is StremioType.Series)
        {
            if (item is not Series series)
            {
                return BadRequest();
            }

            var episodes = series.GetEpisodes(user, dtoOptions, false).ToList();
            var seriesItemOptions = new DtoOptions { Fields = [ItemFields.Overview] };
            var dtos = _dtoService.GetBaseItemDtos(episodes, seriesItemOptions, user);
            var videos = dtos.Select(episode => new VideoDto
            {
                Id = $"jelliomax:{episode.Id}",
                Title = episode.Name,
                Thumbnail = $"{baseUrl}/Items/{episode.Id}/Images/Primary",
                Available = true,
                Episode = episode.IndexNumber ?? 0,
                Season = episode.ParentIndexNumber ?? 0,
                Overview = episode.Overview,
                Released = episode.PremiereDate?.ToString("o"),
            });
            meta.Videos = videos;
        }

        return Ok(new { meta });
    }

    [HttpGet("stream/{stremioType}/jelliomax:{mediaId:guid}.json")]
    public IActionResult GetStream(
        [ConfigFromBase64Json] ConfigModel config,
        [AuthenticatedUser] User user,
        StremioType stremioType,
        Guid mediaId
    )
    {
        LogBuffer.AddLog($"[Stream] Stream request for {stremioType} with ID: {mediaId}", LogLevel.Info);

        var items = _itemResolver.Resolve(user, new LibraryItemId(mediaId));
        if (items.Count == 0)
        {
            LogBuffer.AddLog($"[Stream] Item not found: {mediaId}", LogLevel.Warning);
            // If the item isn't in the library, we can't resolve provider IDs here.
            // Let Stremio fall back to IMDB-based stream routes which include IDs for request flow.
            return Ok(new { streams = Array.Empty<object>() });
        }

        LogBuffer.AddLog($"[Stream] Found {items.Count} item(s) for {mediaId}", LogLevel.Info);
        return GetStreamsResult(user, items, config.AuthToken, config.PublicBaseUrl);
    }

    // One entry that sends the request, or says what became of an earlier one. The request URL stays the same:
    // the request endpoint refuses to send a second request and answers with the current state.
    private static async Task<object[]> JellyseerrStreamsAsync(ConfigModel config, string type, string imdbId, string title, string requestUrl)
    {
        using var client = JellyseerrStatus.CreateClient(config.JellyseerrUrl!, config.JellyseerrApiKey);
        var tmdbId = await JellyseerrStatus.FindTmdbIdAsync(client, type, imdbId, title).ConfigureAwait(false);
        var status = tmdbId is { } id ? await JellyseerrStatus.GetMediaStatusAsync(client, type, id).ConfigureAwait(false) : null;
        var (name, description) = JellyseerrStatus.Describe(status);
        return [new { url = requestUrl, name, description }];
    }

    [HttpGet("stream/movie/tt{imdbId}.json")]
    public async Task<IActionResult> GetStreamImdbMovie(
        [ConfigFromBase64Json] ConfigModel config,
        [AuthenticatedUser] User user,
        string imdbId
    )
    {
        var items = _itemResolver.Resolve(user, new ImdbMovieId($"tt{imdbId}"));

        if (items.Count == 0)
        {
            // No local stream found; provide a Jellyseerr request stream if configured
            if (config.JellyseerrEnabled && !string.IsNullOrWhiteSpace(config.JellyseerrUrl))
            {
                var title = await GetTitleFromCinemeta(imdbId, "movie").ConfigureAwait(false);
                if (!string.IsNullOrWhiteSpace(title))
                {
                    var requestUrl = $"{GetBaseUrl(config.PublicBaseUrl)}/jelliomax/{Request.RouteValues["config"]}/jellyseerr?type=movie&imdbId=tt{imdbId}&title={Uri.EscapeDataString(title)}";
                    return Ok(new { streams = await JellyseerrStreamsAsync(config, "movie", $"tt{imdbId}", title, requestUrl).ConfigureAwait(false) });
                }
            }

            return Ok(new { streams = Array.Empty<object>() });
        }

        return GetStreamsResult(user, items, config.AuthToken, config.PublicBaseUrl);
    }

    [HttpGet("stream/series/tt{imdbId}:{seasonNum:int}:{episodeNum:int}.json")]
    public async Task<IActionResult> GetStreamImdbTv(
        [ConfigFromBase64Json] ConfigModel config,
        [AuthenticatedUser] User user,
        string imdbId,
        int seasonNum,
        int episodeNum
    )
    {
        LogBuffer.AddLog($"[Stream] TV Episode request: IMDB={imdbId}, Season={seasonNum}, Episode={episodeNum}", LogLevel.Info);

        var episodeItems = _itemResolver.Resolve(user, new ImdbEpisodeId($"tt{imdbId}", seasonNum, episodeNum));
        if (episodeItems.Count == 0)
        {
            // IMDb and Jellyfin may number an episode differently (specials, OVAs), so look for it by the air date or title that IMDb gives it.
            var hint = await GetEpisodeHintFromCinemeta(imdbId, seasonNum, episodeNum).ConfigureAwait(false);
            if (hint is { } episodeHint)
            {
                episodeItems = _itemResolver.ResolveByHint(user, new ImdbEpisodeId($"tt{imdbId}", seasonNum, episodeNum), episodeHint);
                LogBuffer.AddLog($"[Stream] Looked up Season {seasonNum}, Episode {episodeNum} by air date and title: {episodeItems.Count} match(es)", LogLevel.Info);
            }
        }

        LogBuffer.AddLog($"[Stream] Found {episodeItems.Count} episode(s) for Season {seasonNum}, Episode {episodeNum}", LogLevel.Info);

        if (episodeItems.Count == 0)
        {
            LogBuffer.AddLog($"[Stream] Episode not found: Season {seasonNum}, Episode {episodeNum}", LogLevel.Warning);
            // Episode not found - show Jellyseerr option if enabled
            if (config.JellyseerrEnabled && !string.IsNullOrWhiteSpace(config.JellyseerrUrl))
            {
                var title = await GetTitleFromCinemeta(imdbId, "tv").ConfigureAwait(false);
                if (!string.IsNullOrWhiteSpace(title))
                {
                    var requestUrl = $"{GetBaseUrl(config.PublicBaseUrl)}/jelliomax/{Request.RouteValues["config"]}/jellyseerr?type=tv&imdbId=tt{imdbId}&title={Uri.EscapeDataString(title)}&season={seasonNum}&episode={episodeNum}";
                    return Ok(new { streams = await JellyseerrStreamsAsync(config, "tv", $"tt{imdbId}", title, requestUrl).ConfigureAwait(false) });
                }
            }

            return Ok(new { streams = Array.Empty<object>() });
        }

        LogBuffer.AddLog($"[Stream] Returning streams for {episodeItems.Count} episode(s)", LogLevel.Info);
        return GetStreamsResult(user, episodeItems, config.AuthToken, config.PublicBaseUrl);
    }
}
