using Magma3.Domain.Models.Force1;

namespace Magma3.Application.Interfaces;

public interface IForce1AssetsClient
{
    Task<IReadOnlyCollection<Ativo>> ObterAtivosAsync(string assetType, int pagination, CancellationToken cancellationToken = default);
}
