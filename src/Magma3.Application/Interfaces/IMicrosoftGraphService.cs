using Magma3.Domain.Models.Integrations;

namespace Magma3.Application.Interfaces;

public interface IMicrosoftGraphService
{
    Task<GraphUserSummary?> GetMeAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<GraphUserSummary>> ListUsersAsync(int top = 10, CancellationToken cancellationToken = default);

    Task SendMailAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
}
