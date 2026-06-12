namespace Magma3.Domain.Models.Integrations;

public sealed record EnvelopeSummary(
    string EnvelopeId,
    string Status,
    DateTimeOffset? StatusChangedAt);
