using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Magma3.Application.Interfaces;
using Magma3.Domain.Models.Integrations;
using Magma3.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Magma3.Infrastructure.Integrations;

public sealed class GoogleMapsService(HttpClient httpClient, IOptions<GoogleMapsOptions> options) : IGoogleMapsService
{
    private readonly GoogleMapsOptions googleMapsOptions = options.Value;

    public async Task<IReadOnlyCollection<GeocodingResult>> GeocodeAddressAsync(string address, CancellationToken cancellationToken = default)
    {
        EnsureConfigured();
        var response = await httpClient.GetFromJsonAsync<GoogleGeocodeResponse>(
            $"json?address={Uri.EscapeDataString(address)}&key={Uri.EscapeDataString(googleMapsOptions.ApiKey)}",
            cancellationToken);

        return MapResults(response);
    }

    public async Task<IReadOnlyCollection<GeocodingResult>> ReverseGeocodeAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        EnsureConfigured();
        var response = await httpClient.GetFromJsonAsync<GoogleGeocodeResponse>(
            $"json?latlng={latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)},{longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}&key={Uri.EscapeDataString(googleMapsOptions.ApiKey)}",
            cancellationToken);

        return MapResults(response);
    }

    public async Task<GeocodingResult?> GetFirstCoordinateAsync(string address, CancellationToken cancellationToken = default)
    {
        return (await GeocodeAddressAsync(address, cancellationToken)).FirstOrDefault();
    }

    private void EnsureConfigured()
    {
        if (string.IsNullOrWhiteSpace(googleMapsOptions.ApiKey))
        {
            throw new InvalidOperationException("Configure GoogleMaps:ApiKey para usar a integração Google Maps Geocoding.");
        }
    }

    private static IReadOnlyCollection<GeocodingResult> MapResults(GoogleGeocodeResponse? response)
    {
        return response?.Results?.Select(result => new GeocodingResult(
            result.FormattedAddress ?? string.Empty,
            result.Geometry?.Location?.Lat ?? 0,
            result.Geometry?.Location?.Lng ?? 0,
            result.PlaceId ?? string.Empty)).ToList() ?? [];
    }

    private sealed class GoogleGeocodeResponse
    {
        [JsonPropertyName("results")]
        public List<GoogleResult>? Results { get; set; }
    }

    private sealed class GoogleResult
    {
        [JsonPropertyName("formatted_address")]
        public string? FormattedAddress { get; set; }

        [JsonPropertyName("place_id")]
        public string? PlaceId { get; set; }

        [JsonPropertyName("geometry")]
        public GoogleGeometry? Geometry { get; set; }
    }

    private sealed class GoogleGeometry
    {
        [JsonPropertyName("location")]
        public GoogleLocation? Location { get; set; }
    }

    private sealed class GoogleLocation
    {
        [JsonPropertyName("lat")]
        public double Lat { get; set; }

        [JsonPropertyName("lng")]
        public double Lng { get; set; }
    }
}
