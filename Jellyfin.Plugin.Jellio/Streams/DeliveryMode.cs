namespace Jellyfin.Plugin.Jellio.Streams;

public enum DeliveryMode
{
    // First value is the default: HLS entries only, as before the original file stream existed.
    HlsOnly,
    DirectAndHls,
    DirectOnly,
}
