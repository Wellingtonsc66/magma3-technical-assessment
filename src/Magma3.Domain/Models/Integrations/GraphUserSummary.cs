namespace Magma3.Domain.Models.Integrations;

public sealed record GraphUserSummary(
    string? Id,
    string? DisplayName,
    string? Mail,
    string? UserPrincipalName);
