using System.Collections.Generic;
using Jellyfin.Data.Enums;
using System.Globalization;
using System.Linq;
using MediaBrowser.Model.Dto;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.Jellio.Streams;

/// <summary>
/// Builds the description of the "Original file" entry, so the user can tell what the file is before playing it.
/// </summary>
public static class StreamLabelFormatter
{
    private const string Title = "Original file";

    /// <summary>
    /// Describes a media source, for example "Original file · HEVC · 2160p · HDR10 · 45 Mbps" and a second line with the track counts.
    /// </summary>
    /// <param name="source">The media source that the entry plays.</param>
    /// <param name="includeSourceName">True when the item has several media sources, so the name tells them apart.</param>
    /// <returns>The description. Without any video information it is the plain "Original file" text.</returns>
    public static string OriginalFile(MediaSourceInfo source, bool includeSourceName)
    {
        var streams = source.MediaStreams ?? [];
        var head = includeSourceName ? $"{Title} · {source.Name}" : Title;

        var specs = VideoSpecs(streams.FirstOrDefault(stream => stream.Type == MediaStreamType.Video), source.Bitrate);
        var tracks = TrackCounts(streams);

        var firstLine = specs.Count == 0 ? head : $"{head} · {string.Join(" · ", specs)}";
        return tracks.Length == 0 ? $"{firstLine} · all audio and subtitle tracks" : $"{firstLine}\n{tracks}";
    }

    private static List<string> VideoSpecs(MediaStream? video, int? bitrate)
    {
        var specs = new List<string>();
        if (video is null)
        {
            return specs;
        }

        if (!string.IsNullOrEmpty(video.Codec))
        {
            specs.Add(CodecName(video.Codec));
        }

        if (video.Height is > 0)
        {
            specs.Add($"{video.Height.Value.ToString(CultureInfo.InvariantCulture)}p");
        }

        if (video.VideoRangeType is not (VideoRangeType.Unknown or VideoRangeType.SDR))
        {
            specs.Add(video.VideoRangeType.ToString());
        }

        var totalBitrate = bitrate ?? video.BitRate;
        if (totalBitrate is > 0)
        {
            specs.Add($"{(totalBitrate.Value / 1_000_000.0).ToString("0", CultureInfo.InvariantCulture)} Mbps");
        }

        return specs;
    }

    private static string TrackCounts(IReadOnlyList<MediaStream> streams)
    {
        var audio = streams.Count(stream => stream.Type == MediaStreamType.Audio);
        var subtitles = streams.Count(stream => stream.Type == MediaStreamType.Subtitle);
        if (audio == 0 && subtitles == 0)
        {
            return string.Empty;
        }

        return $"{audio.ToString(CultureInfo.InvariantCulture)} audio · {subtitles.ToString(CultureInfo.InvariantCulture)} subtitle tracks";
    }

    private static string CodecName(string codec) => codec.ToLowerInvariant() switch
    {
        "h264" => "H.264",
        "hevc" => "HEVC",
        "av1" => "AV1",
        "vp9" => "VP9",
        "mpeg4" => "MPEG-4",
        var other => other.ToUpperInvariant(),
    };
}
