using Jellyfin.Plugin.Jellio.Helpers;

namespace Jellyfin.Plugin.Jellio.Tests.Helpers;

public class LogBufferTests
{
    [Theory]
    [InlineData("URL: https://x/Videos/1/master.m3u8?mediaSourceId=a&ApiKey=abc123&videoCodec=h264", "URL: https://x/Videos/1/master.m3u8?mediaSourceId=a&ApiKey=***&videoCodec=h264")]
    [InlineData("https://x/stream?apikey=abc123", "https://x/stream?apikey=***")]
    [InlineData("https://x/stream?api_key=abc123 next", "https://x/stream?api_key=*** next")]
    [InlineData("Subtitles/1/0/Stream.srt?ApiKey=tok", "Subtitles/1/0/Stream.srt?ApiKey=***")]
    [InlineData("nothing secret here", "nothing secret here")]
    public void RedactSecrets_HidesTheTokenValueAndKeepsTheRest(string message, string expected)
    {
        Assert.Equal(expected, LogBuffer.RedactSecrets(message));
    }

    [Fact]
    public void AddLog_StoresTheRedactedMessage()
    {
        LogBuffer.Clear();

        LogBuffer.AddLog("URL: https://x/stream?ApiKey=secret-token");

        var entry = Assert.Single(LogBuffer.GetLogs());
        Assert.DoesNotContain("secret-token", entry.Message);
        LogBuffer.Clear();
    }
}
