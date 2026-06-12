using Magma3.Domain.Models.Force1;

namespace Magma3.Application.Interfaces;

public interface IAssetCommunicationService
{
    Task<IReadOnlyCollection<ComputadorSemComunicacao>> ObterComputadoresSemComunicacaoAsync(int dias = 60, CancellationToken cancellationToken = default);
}
