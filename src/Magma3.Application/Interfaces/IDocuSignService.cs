using Magma3.Domain.Models.Integrations;

namespace Magma3.Application.Interfaces;

public interface IDocuSignService
{
    Task<EnvelopeSummary> CreateEnvelopeAsync(string recipientEmail, string recipientName, CancellationToken cancellationToken = default);

    Task<EnvelopeSummary> GetEnvelopeStatusAsync(string envelopeId, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<string>> ListEnvelopeRecipientsAsync(string envelopeId, CancellationToken cancellationToken = default);
}
