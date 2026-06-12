namespace Magma3.Domain.Models.Integrations;

public sealed record GeocodingResult(
    string FormattedAddress,
    double Latitude,
    double Longitude,
    string PlaceId);
