using Magma3.Application.Interfaces;
using Magma3.Domain.Models.Force1;

namespace Magma3.Application.Services;

public sealed class AssetCommunicationService(IForce1AssetsClient force1AssetsClient) : IAssetCommunicationService
{
    private const int PageSize = 100;

    public async Task<IReadOnlyCollection<ComputadorSemComunicacao>> ObterComputadoresSemComunicacaoAsync(
        int dias = 60,
        CancellationToken cancellationToken = default)
    {
        if (dias <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dias), "A quantidade de dias deve ser maior que zero.");
        }

        var limite = DateTimeOffset.UtcNow.AddDays(-dias);
        var resultado = new List<ComputadorSemComunicacao>();

        for (var pagina = 0; ; pagina++)
        {
            var ativos = await force1AssetsClient.ObterAtivosAsync("computador", pagina, cancellationToken);

            foreach (var ativo in ativos.Where(ativo => ativo.AgentDataLastCommunication is not null && ativo.AgentDataLastCommunication < limite))
            {
                var diasSemComunicacao = (int)Math.Floor((DateTimeOffset.UtcNow - ativo.AgentDataLastCommunication!.Value).TotalDays);
                resultado.Add(new ComputadorSemComunicacao(ativo.Id, ativo.Name, ativo.AgentDataLastCommunication, diasSemComunicacao));
            }

            if (ativos.Count < PageSize)
            {
                break;
            }
        }

        return resultado.OrderByDescending(computador => computador.DiasSemComunicacao).ToList();
    }
}
