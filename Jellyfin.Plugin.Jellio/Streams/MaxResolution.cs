namespace Jellyfin.Plugin.Jellio.Streams;

// The value of a capped resolution is its maximum height in pixels, which is what Jellyfin's maxHeight takes.
public enum MaxResolution
{
    Original = 0,
    P2160 = 2160,
    P1440 = 1440,
    P1080 = 1080,
    P720 = 720,
}
