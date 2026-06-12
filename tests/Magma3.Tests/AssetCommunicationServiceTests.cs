using Magma3.Application.Interfaces;
using Magma3.Application.Services;
using Magma3.Domain.Models.Force1;

namespace Magma3.Tests;

public sealed class AssetCommunicationServiceTests
{
    [Fact]
    public async Task ObterComputadoresSemComunicacaoAsync_RetornaApenasComputadoresAcimaDoLimite()
    {
        var client = new FakeForce1AssetsClient([
            new Ativo { Id = "1", Name = "PC antigo", AgentDataLastCommunication = DateTimeOffset.UtcNow.AddDays(-90) },
            new Ativo { Id = "2", Name = "PC recente", AgentDataLastCommunication = DateTimeOffset.UtcNow.AddDays(-10) },
            new Ativo { Id = "3", Name = "PC sem data", AgentDataLastCommunication = null }
        ]);
        var service = new AssetCommunicationService(client);

        var result = await service.ObterComputadoresSemComunicacaoAsync(60);

        var computador = Assert.Single(result);
        Assert.Equal("1", computador.Id);
        Assert.True(computador.DiasSemComunicacao >= 89);
    }

    [Fact]
    public async Task ObterComputadoresSemComunicacaoAsync_RejeitaDiasInvalidos()
    {
        var service = new AssetCommunicationService(new FakeForce1AssetsClient([]));

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.ObterComputadoresSemComunicacaoAsync(0));
    }

    private sealed class FakeForce1AssetsClient(IReadOnlyCollection<Ativo> ativos) : IForce1AssetsClient
    {
        public Task<IReadOnlyCollection<Ativo>> ObterAtivosAsync(string assetType, int pagination, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(pagination == 0 ? ativos : Array.Empty<Ativo>() as IReadOnlyCollection<Ativo>);
        }
    }
}
