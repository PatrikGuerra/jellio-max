using Jellyfin.Data.Enums;
using Jellyfin.Plugin.Jellio.Streams;
using MediaBrowser.Model.Dto;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.Jellio.Tests.Streams;

public class StreamLabelFormatterTests
{
    [Fact]
    public void OriginalFile_Hdr4kSource_ShowsCodecResolutionRangeAndBitrate()
    {
        var source = new MediaSourceInfo
        {
            Name = "Remux",
            Bitrate = 45_400_000,
            MediaStreams =
            [
                new() { Type = MediaStreamType.Video, Codec = "hevc", Height = 2160, BitDepth = 10, ColorTransfer = "smpte2084", ColorPrimaries = "bt2020", ColorSpace = "bt2020nc" },
                new() { Type = MediaStreamType.Audio, Codec = "truehd" },
                new() { Type = MediaStreamType.Audio, Codec = "ac3" },
                new() { Type = MediaStreamType.Subtitle, Codec = "subrip" },
            ],
        };

        Assert.Equal("Original file · HEVC · 2160p · HDR10 · 45 Mbps\n2 audio · 1 subtitle tracks", StreamLabelFormatter.OriginalFile(source, includeSourceName: false));
    }

    [Fact]
    public void OriginalFile_SdrSource_LeavesTheRangeOut()
    {
        var source = new MediaSourceInfo
        {
            Name = "WEB",
            MediaStreams =
            [
                new() { Type = MediaStreamType.Video, Codec = "h264", Height = 1080 },
                new() { Type = MediaStreamType.Audio, Codec = "aac" },
            ],
        };

        Assert.Equal("Original file · H.264 · 1080p\n1 audio · 0 subtitle tracks", StreamLabelFormatter.OriginalFile(source, includeSourceName: false));
    }

    [Fact]
    public void OriginalFile_SeveralSources_StartsWithTheSourceName()
    {
        var source = new MediaSourceInfo
        {
            Name = "Director's cut",
            MediaStreams = [new() { Type = MediaStreamType.Video, Codec = "av1", Height = 720 }],
        };

        Assert.StartsWith("Original file · Director's cut · AV1 · 720p", StreamLabelFormatter.OriginalFile(source, includeSourceName: true));
    }

    [Fact]
    public void OriginalFile_NoStreamInformation_KeepsThePlainText()
    {
        Assert.Equal("Original file · all audio and subtitle tracks", StreamLabelFormatter.OriginalFile(new MediaSourceInfo { Name = "x" }, includeSourceName: false));
    }
}
