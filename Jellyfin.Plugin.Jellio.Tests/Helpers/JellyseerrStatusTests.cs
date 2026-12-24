using System.Text.Json;
using Jellyfin.Plugin.Jellio.Helpers;

namespace Jellyfin.Plugin.Jellio.Tests.Helpers;

public class JellyseerrStatusTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(3, true)]
    [InlineData(4, true)]
    [InlineData(5, true)]
    public void IsRequested_IsTrueOnlyWhenJellyseerrAlreadyTracksARequest(int? status, bool expected)
    {
        Assert.Equal(expected, JellyseerrStatus.IsRequested(status));
    }

    [Theory]
    [InlineData("""{"mediaInfo":{"status":3}}""", 3)]
    [InlineData("""{"mediaInfo":null}""", null)]
    [InlineData("""{"title":"Not requested yet"}""", null)]
    public void ParseMediaStatus_ReadsTheStatusOfTheDetailAnswer(string json, int? expected)
    {
        using var document = JsonDocument.Parse(json);

        Assert.Equal(expected, JellyseerrStatus.ParseMediaStatus(document.RootElement));
    }

    [Fact]
    public void Describe_NotRequested_OffersTheRequest()
    {
        Assert.Equal("📥 Request via Jellyseerr", JellyseerrStatus.Describe(null).Name);
        Assert.Equal("📥 Request via Jellyseerr", JellyseerrStatus.Describe(1).Name);
    }

    [Fact]
    public void Describe_RequestedStates_EachHaveTheirOwnName()
    {
        var names = new[] { 2, 3, 4, 5 }.Select(status => JellyseerrStatus.Describe(status).Name).Distinct().ToList();

        Assert.Equal(4, names.Count);
        Assert.DoesNotContain("📥 Request via Jellyseerr", names);
    }
}
