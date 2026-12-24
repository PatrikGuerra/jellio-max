using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.Jellio.Streams;

// Adaptive copies a stream when the player can decode it and transcodes otherwise.
// Force always transcodes. No always copies, so a player that cannot decode the stream fails.
public enum TranscodeMode
{
    Adaptive,
    Force,
    No,
}

/// <summary>
/// How a stream request asks Jellyfin to copy or transcode the video and the audio.
/// </summary>
/// <param name="Video">The mode for the video stream.</param>
/// <param name="Audio">The mode for the audio stream.</param>
/// <param name="MaxBitrateMbps">The video bitrate above which Jellyfin transcodes, in Mbps. Zero means no limit.</param>
public sealed record TranscodePolicy(TranscodeMode Video = TranscodeMode.Adaptive, TranscodeMode Audio = TranscodeMode.Adaptive, int MaxBitrateMbps = 0)
{
    public static TranscodePolicy Default { get; } = new();

    public int? MaxVideoBitrate => MaxBitrateMbps > 0 ? MaxBitrateMbps * 1_000_000 : null;

    /// <summary>
    /// Gets the codec Jellyfin writes for the video stream under this policy.
    /// </summary>
    /// <param name="stream">The source video stream.</param>
    /// <returns>The source codec when Jellyfin copies it, otherwise the codec it transcodes to.</returns>
    public string VideoOutputCodec(MediaStream stream)
    {
        var exceedsBitrate = MaxVideoBitrate is { } max && stream.BitRate > max;
        return OutputCodec(stream, DeclaredCodecs.StremioPlayerVideo, Video, exceedsBitrate);
    }

    public string AudioOutputCodec(MediaStream stream) =>
        OutputCodec(stream, DeclaredCodecs.StremioPlayerAudio, Audio, exceedsBitrate: false);

    private static string OutputCodec(MediaStream stream, DeclaredCodecs declared, TranscodeMode mode, bool exceedsBitrate) =>
        mode switch
        {
            TranscodeMode.No => stream.Codec,
            TranscodeMode.Force => declared.FallbackTranscodeTarget,
            _ => exceedsBitrate ? declared.FallbackTranscodeTarget : declared.OutputCodecFor(stream.Codec),
        };
}
