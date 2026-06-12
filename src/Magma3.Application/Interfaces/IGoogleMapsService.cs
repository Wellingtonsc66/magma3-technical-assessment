using Magma3.Domain.Models.Integrations;

namespace Magma3.Application.Interfaces;

public interface IGoogleMapsService
{
    Task<IReadOnlyCollection<GeocodingResult>> GeocodeAddressAsync(string address, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<GeocodingResult>> ReverseGeocodeAsync(double latitude, double longitude, CancellationToken cancellationToken = default);

    Task<GeocodingResult?> GetFirstCoordinateAsync(string address, CancellationToken cancellationToken = default);
}
