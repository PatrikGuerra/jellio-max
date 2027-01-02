using Jellyfin.Plugin.Jellio.Library;

namespace Jellyfin.Plugin.Jellio.Tests.Library;

public class EpisodeNumbersTests
{
    [Theory]
    [InlineData(2, 3, 2, true)]
    [InlineData(2, 3, 3, true)]
    [InlineData(2, 3, 4, false)]
    [InlineData(2, 3, 1, false)]
    [InlineData(5, null, 5, true)]
    [InlineData(5, null, 6, false)]
    [InlineData(5, 4, 5, true)] // a last number below the first is ignored
    [InlineData(null, null, 1, false)]
    public void Covers_IsTrueOnlyInsideTheFilesRange(int? first, int? last, int wanted, bool expected)
    {
        Assert.Equal(expected, EpisodeNumbers.Covers(first, last, wanted));
    }
}
