using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Magma3.Application.Interfaces;
using Magma3.Domain.Models.Force1;
using Magma3.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Magma3.Infrastructure.Force1;

public sealed class Force1ApiClient(HttpClient httpClient, IOptions<Force1Options> options) : IForce1AssetsClient
{
    private readonly Force1Options force1Options = options.Value;
    private string? accessToken;

    public async Task<IReadOnlyCollection<Ativo>> ObterAtivosAsync(string assetType, int pagination, CancellationToken cancellationToken = default)
    {
        await EnsureAuthenticatedAsync(cancellationToken);

        using var response = await httpClient.GetAsync($"/v2/Force1/GetAssets?assetType={Uri.EscapeDataString(assetType)}&pagination={pagination}", cancellationToken);
        response.EnsureSuccessStatusCode();

        var ativos = await response.Content.ReadFromJsonAsync<List<Ativo>>(cancellationToken: cancellationToken);
        return ativos ?? [];
    }

    private async Task EnsureAuthenticatedAsync(CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            return;
        }

        if (string.IsNullOrWhiteSpace(force1Options.Enterprise) || string.IsNullOrWhiteSpace(force1Options.Login) || string.IsNullOrWhiteSpace(force1Options.Password))
        {
            throw new InvalidOperationException("Configure Force1:Enterprise, Force1:Login e Force1:Password para consumir a API Force1.");
        }

        using var response = await httpClient.PostAsJsonAsync("/v2/Auth/Login", new
        {
            force1Options.Enterprise,
            force1Options.Login,
            force1Options.Password
        }, cancellationToken);

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        accessToken = ExtractToken(content);

        if (string.IsNullOrWhiteSpace(accessToken))
        {
            throw new InvalidOperationException("A autenticação Force1 não retornou um token reconhecível.");
        }

        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    }

    private static string? ExtractToken(string content)
    {
        using var document = JsonDocument.Parse(content);

        if (document.RootElement.ValueKind == JsonValueKind.String)
        {
            return document.RootElement.GetString();
        }

        foreach (var propertyName in new[] { "token", "accessToken", "access_token", "Token", "AccessToken" })
        {
            if (document.RootElement.TryGetProperty(propertyName, out var tokenProperty))
            {
                return tokenProperty.GetString();
            }
        }

        return null;
    }
}
