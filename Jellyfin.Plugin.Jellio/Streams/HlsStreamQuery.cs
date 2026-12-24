using System.Collections.Generic;
using System.Globalization;

namespace Jellyfin.Plugin.Jellio.Streams;

/// <summary>
/// The query parameters of the Jellyfin <c>master.m3u8</c> request for one stream entry.
/// </summary>
public static class HlsStreamQuery
{
    public static IReadOnlyList<KeyValuePair<string, string?>> For(
        EntryStreams entry,
        string mediaSourceId,
        string authToken,
        MaxResolution maxResolution = MaxResolution.Original,
        TranscodePolicy? policy = null)
    {
        policy ??= TranscodePolicy.Default;

        KeyValuePair<string, string?>[] segmentContainer = SegmentContainerSelection.For(entry, policy) == SegmentContainer.Fmp4
            ? [new("segmentContainer", "mp4")]
            : [];

        KeyValuePair<string, string?>[] audioStreamIndex = entry.AudioTrack is null
            ? []
            : [new("audioStreamIndex", entry.AudioTrack.StreamIndex.ToString(CultureInfo.InvariantCulture))];

        KeyValuePair<string, string?>[] maxHeight = maxResolution == MaxResolution.Original
            ? []
            : [new("maxHeight", ((int)maxResolution).ToString(CultureInfo.InvariantCulture))];

        KeyValuePair<string, string?>[] maxBitrate = policy.MaxVideoBitrate is { } bitrate
            ? [new("videoBitRate", bitrate.ToString(CultureInfo.InvariantCulture))]
            : [];

        KeyValuePair<string, string?>[] noVideoCopy = policy.Video == TranscodeMode.Force ? [new("allowVideoStreamCopy", "false")] : [];
        KeyValuePair<string, string?>[] noAudioCopy = policy.Audio == TranscodeMode.Force ? [new("allowAudioStreamCopy", "false")] : [];

        // "No transcode" declares the source codec as playable, so Jellyfin copies the stream whatever it is.
        var videoCodec = policy.Video == TranscodeMode.No && entry.Video is not null ? entry.Video.Codec : DeclaredCodecs.StremioPlayerVideo.QueryValue;
        var audioCodec = policy.Audio == TranscodeMode.No && entry.Audio is not null ? entry.Audio.Codec : DeclaredCodecs.StremioPlayerAudio.QueryValue;

        return
        [
            new("mediaSourceId", mediaSourceId),
            new("ApiKey", authToken),
            new("videoCodec", videoCodec),
            new("audioCodec", audioCodec),
            .. audioStreamIndex,
            .. segmentContainer,
            .. maxHeight,
            .. maxBitrate,
            .. noVideoCopy,
            .. noAudioCopy,
        ];
    }
}
