using System.Linq;
using Jellyfin.Plugin.Jellio.Streams;
using MediaBrowser.Model.Dto;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.Jellio.Tests.Streams;

public class TranscodePolicyTests
{
    [Fact]
    public void Query_ForceVideoAndAudio_DisablesStreamCopy()
    {
        var query = QueryFor(Video("h264"), Audio("aac"), new TranscodePolicy(TranscodeMode.Force, TranscodeMode.Force));

        Assert.Equal("false", Value(query, "allowVideoStreamCopy"));
        Assert.Equal("false", Value(query, "allowAudioStreamCopy"));
    }

    [Fact]
    public void Query_NoTranscode_DeclaresTheSourceCodecs()
    {
        var query = QueryFor(Video("av1"), Audio("dts"), new TranscodePolicy(TranscodeMode.No, TranscodeMode.No));

        Assert.Equal("av1", Value(query, "videoCodec"));
        Assert.Equal("dts", Value(query, "audioCodec"));
    }

    [Fact]
    public void Query_DefaultPolicy_IsTheAdaptiveQueryWithoutExtras()
    {
        var query = QueryFor(Video("h264"), Audio("aac"), TranscodePolicy.Default);

        Assert.Equal("h264,hevc,av1", Value(query, "videoCodec"));
        Assert.Null(Value(query, "allowVideoStreamCopy"));
        Assert.Null(Value(query, "videoBitRate"));
    }

    [Fact]
    public void Query_MaxBitrate_IsSentInBitsPerSecond()
    {
        var query = QueryFor(Video("h264"), Audio("aac"), new TranscodePolicy(MaxBitrateMbps: 8));

        Assert.Equal("8000000", Value(query, "videoBitRate"));
    }

    [Theory]
    [InlineData("av1", TranscodeMode.Adaptive, 0, SegmentContainer.Fmp4)]
    [InlineData("av1", TranscodeMode.Force, 0, SegmentContainer.MpegTs)] // forced to h264
    [InlineData("h264", TranscodeMode.No, 0, SegmentContainer.MpegTs)]
    [InlineData("av1", TranscodeMode.No, 0, SegmentContainer.Fmp4)] // copied as it is
    public void Container_FollowsWhatJellyfinWrites(string videoCodec, TranscodeMode mode, int maxMbps, SegmentContainer expected)
    {
        var entry = EntryFor(Video(videoCodec, bitRate: 4_000_000), Audio("aac"));

        Assert.Equal(expected, SegmentContainerSelection.For(entry, new TranscodePolicy(mode, TranscodeMode.Adaptive, maxMbps)));
    }

    [Fact]
    public void Container_VideoAboveTheBitrateLimit_IsTranscodedToH264()
    {
        var entry = EntryFor(Video("av1", bitRate: 20_000_000), Audio("aac"));

        Assert.Equal(SegmentContainer.MpegTs, SegmentContainerSelection.For(entry, new TranscodePolicy(MaxBitrateMbps: 10)));
        Assert.Equal(SegmentContainer.Fmp4, SegmentContainerSelection.For(entry, new TranscodePolicy(MaxBitrateMbps: 30)));
    }

    private static EntryStreams EntryFor(MediaStream video, MediaStream audio) =>
        Assert.Single(EntryStreams.ForSource(new MediaSourceInfo { MediaStreams = [video, audio] }));

    private static System.Collections.Generic.IReadOnlyList<System.Collections.Generic.KeyValuePair<string, string?>> QueryFor(MediaStream video, MediaStream audio, TranscodePolicy policy) =>
        HlsStreamQuery.For(EntryFor(video, audio), "source-id", "token", MaxResolution.Original, policy);

    private static string? Value(System.Collections.Generic.IReadOnlyList<System.Collections.Generic.KeyValuePair<string, string?>> query, string key) =>
        query.FirstOrDefault(parameter => parameter.Key == key).Value;

    private static MediaStream Video(string codec, int bitRate = 4_000_000) =>
        new() { Type = MediaStreamType.Video, Index = 0, Codec = codec, BitRate = bitRate };

    private static MediaStream Audio(string codec) => new() { Type = MediaStreamType.Audio, Index = 1, Codec = codec, Channels = 2 };
}
