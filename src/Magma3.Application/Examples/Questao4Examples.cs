using System.Net.Http.Json;
using Magma3.Domain.Models.Force1;

namespace Magma3.Application.Examples;

public sealed class Questao4Examples(HttpClient httpClient)
{
    public async Task<IReadOnlyCollection<Ativo>> PegaAtivosAsync(string cidade, CancellationToken cancellationToken = default)
    {
        using var resposta = await httpClient.GetAsync("/v2/Force1/GetAssets?assetType=computador&pagination=0", cancellationToken);
        resposta.EnsureSuccessStatusCode();

        var ativos = await resposta.Content.ReadFromJsonAsync<List<Ativo>>(cancellationToken: cancellationToken);
        return ativos ?? [];
    }
}
