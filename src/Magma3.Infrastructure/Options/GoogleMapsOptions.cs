namespace Magma3.Infrastructure.Options;

public sealed class GoogleMapsOptions
{
    public const string SectionName = "GoogleMaps";

    public string BaseUrl { get; set; } = "https://maps.googleapis.com/maps/api/geocode/";

    public string ApiKey { get; set; } = string.Empty;
}
