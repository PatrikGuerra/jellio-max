# Jellio Max
[![Release](https://img.shields.io/github/v/release/PatrikGuerra/jellio-max)](https://github.com/PatrikGuerra/jellio-max/releases)

Stream your Jellyfin library directly in Stremio with seamless integration.

**Jellio Max** is a fork of a fork of a fork:

- [**Jellio**](https://github.com/vanchaxy/jellio) by [Vanchaxy](https://github.com/vanchaxy) - the original Jellyfin↔Stremio bridge.
- [**Jellio+**](https://github.com/InfiniteAvenger/jellio-plus) by [InfiniteAvenger](https://github.com/InfiniteAvenger) - fork adding Jellyfin 10.11.x support.
- [**Jellio++**](https://github.com/wujekbogdan/jellio-plus-plus) by [wujekbogdan](https://github.com/wujekbogdan) - adds Jellyfin 12 support, one stream entry per audio track, HLS streaming with proper seeking, OpenSubtitles hashes, public base URL support and Jellyfin subtitles.
- **Jellio Max** - this fork, on top of the current Jellio++. Adds the original file stream with every audio and subtitle track ([PR #41](https://github.com/wujekbogdan/jellio-plus-plus/pull/41)), and rewrites the best ideas of the two forks below on Jellio++'s code. It has its own plugin ID, DLL, addon ID and URLs (`/jelliomax/...`), so it installs next to Jellio++ without overwriting it.

Other forks this one took ideas from (no code was copied, each feature was rewritten):

| Plugin | Author | What Jellio Max took from it |
|---|---|---|
| [Jellio+++](https://github.com/hexSB/jellio-plus-plus-plus) | [hexSB](https://github.com/hexSB) | video and audio transcoding modes, maximum bitrate, Jellyseerr request status, no duplicate requests |
| [Jellio Direct](https://github.com/CXZP/jellio-direct) | [CXZP](https://github.com/CXZP) | stream delivery modes, maximum HLS resolution, catalog logos and backgrounds, plain-text descriptions, episodes that IMDb numbers differently, Episode list option, settings page with a side menu |

**Install only one of them in Stremio.** If two of these addons are added, every catalog and stream shows up twice.

## Features

- **Full Library Integration** - Access your entire Jellyfin movie and TV show collection in Stremio
- **Cross-Platform** - Works on all Stremio-supported devices (Windows, macOS, Linux, Android, iOS)
- **Jellyseerr Integration** - Optional integration with Jellyseerr for content requests
- **Multiple Formats** - Supports various video codecs and quality options.
- **Original File Stream** - Optional stream with the untouched file, so the player can switch audio and subtitle tracks. Its description shows the codec, resolution, HDR type and bitrate, for example `HEVC · 2160p · HDR10 · 45 Mbps`
- **Stream Delivery Modes** - HLS only, original file + HLS, or original file only
- **Transcoding Control** - Adaptive, always or never transcode, for video and audio separately, plus maximum resolution and bitrate for HLS
- **Catalog Art** - Logos, backgrounds and plain-text descriptions in Stremio
- **Jellyseerr Status** - Shows whether a request is pending, downloading or available, and never sends the same request twice
- **Subtitle Control** - Offers the subtitles of MP4 files (`mov_text`), and lets you pick the languages, the order and the most subtitles per video
- **Mixed Libraries** - Libraries with movies and series together get a movie catalog and a series catalog
- **Episode Matching** - Finds episodes that IMDb numbers differently from Jellyfin (specials, OVAs), files that hold two episodes ("Episodes 2-3"), or lists series with Jellyfin's own episode list

## Settings

The settings page has one section per topic. The Save button at the bottom saves every section.

| General | Libraries |
|---|---|
| ![General settings](assets/settings-general.png) | ![Library settings](assets/settings-libraries.png) |
| **Streams** | **Series** |
| ![Stream settings](assets/settings-streams.png) | ![Series settings](assets/settings-series.png) |
| **Jellyseerr** | **Install** |
| ![Jellyseerr settings](assets/settings-jellyseerr.png) | ![Install links](assets/settings-install.png) |
| **Logs** | |
| ![Logs](assets/settings-logs.png) | |

## How it Works

### Browsing Your Library in Stremio

Jellio Max allows you to instantly stream media from your Jellyfin server through Stremio. Simply search for the media in Stremio, and if it is on your Jellyfin server, it will appear!

![Jellio Max Streaming in Stremio](assets/jellio-stream.PNG)

### Stream delivery
Pick "Stream delivery" in the plugin settings:
- **HLS only** (default): the regular streams, one per audio track.
- **Original file + HLS**: adds an "Original file" stream first. It plays the file as it is, with every audio and subtitle track, so you can switch tracks in Stremio's player (for example a dual-audio file). The HLS streams stay as a fallback for devices that cannot play the file directly.
- **Original file only**: just the "Original file" stream.

"Maximum HLS resolution" caps the height of the HLS streams (4K, 1440p, 1080p or 720p). The default is Original, no cap. The original file stream is never scaled.

"Episode list" picks where series get their episodes. Cinemeta (default) uses IMDb's list, so other Stremio addons keep working with your series, and episodes that IMDb numbers differently from Jellyfin (specials, OVAs) are still found by air date or title. Jellyfin shows your own seasons, numbering and thumbnails, but other addons do not recognize those series.

"Subtitles" controls the subtitle list that Stremio shows:
- **Offer subtitles of MP4 files** (on by default): the text subtitles of MP4 files (`mov_text`) are converted to SRT by Jellyfin when Stremio asks. The first request for a big file can take some time.
- **Preferred languages**: codes separated by commas, in the order you want, for example `por, eng`. `pt-BR` and `en` work too. Empty means every language. Only subtitles in these languages are offered.
- **Offer every subtitle when none matches** (on by default): turn it off to offer nothing when the file has none of your languages.
- **Most subtitles per video**: 0 means no limit.

"Transcoding" (under **Advanced** in the Streams section) sets the video and the audio to Adaptive (default: copy when Stremio can decode the stream, transcode otherwise), Always transcode, or Never transcode (copy everything, so a player that cannot decode it fails). "Maximum video bitrate" transcodes video above that bitrate; 0 means no limit. These settings apply to the HLS streams only.

### Jellyseerr Integration

Enable the optional Jellyseerr functionality to be able to directly request media to be sent to Jellyseerr with a simple in-app solution.

![Jellyseerr Integration](assets/jellyseer-integration.PNG)

### Download

[Download](https://github.com/PatrikGuerra/jellio-max/releases/latest) the most recent plugin zip from the releases page.

NOTICE: **Jellyfin 12 or later is required**. On Jellyfin 10.11.x, use [Jellio++ v1.6.0](https://github.com/wujekbogdan/jellio-plus-plus/releases/tag/v1.6.0).

### Installation

NOTICE: Your Jellyfin instance needs to be reachable over HTTPS because Stremio requires HTTPS for addon URLs. You need an HTTPS tunnel such as Cloudflare Tunnel, Tailscale Funnel, ngrok, etc.

1. Open Jellyfin Dashboard > Plugins > Manage Repositories
2. Click "New Repository" and add "Jellio Max" for the name, and `https://raw.githubusercontent.com/PatrikGuerra/jellio-max/metadata/jellyfin-repo-manifest.json` for the repository url
3. Go back to Plugins, and under "All" find and install Jellio Max
4. Restart Jellyfin
5. Jellyfin Dashboard > Plugins > Installed > Jellio Max and then click "Settings"
6. In **Libraries**, select which libraries you want to be included in Stremio
7. In **General**, set your Public URL for Jellyfin (e.g. `https://jellyfin.yourserver.com`)
8. (Optional) In **Streams** and **Series**, pick the stream delivery, transcoding and episode list. In **Jellyseerr**, input your local Jellyseerr url (e.g. `http://192.168.0.105:5055`) and your Jellyseerr API key
9. Click "Save Configuration to Jellyfin"
10. Lastly, open **Install** and click "Install", or copy that link and paste it in your Stremio addons. You're all done!

## Development

### Backend stack

Build the plugin and start Jellyfin + Stremio:

```bash
docker compose run --rm dotnet-builder
docker compose up -d
```

Jellyfin: <http://localhost:8096>. Stremio: <http://localhost:11470>. Test media goes in `./media/movies/` and `./media/shows/`.

### Plugin UI

```bash
cd jellio-web
npm install
npm run dev
```

Served at http://localhost:5173/jelliomax/. All API calls are mocked with MSW; the UI does not connect to any backend.
