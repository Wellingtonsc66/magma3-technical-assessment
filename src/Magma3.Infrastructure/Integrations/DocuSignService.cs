using DocuSign.eSign.Api;
using DocuSign.eSign.Client;
using DocuSign.eSign.Model;
using Magma3.Application.Interfaces;
using Magma3.Infrastructure.Options;
using Microsoft.Extensions.Options;
using EnvelopeSummaryDto = Magma3.Domain.Models.Integrations.EnvelopeSummary;

namespace Magma3.Infrastructure.Integrations;

public sealed class DocuSignService(IOptions<DocuSignOptions> options) : IDocuSignService
{
    private readonly DocuSignOptions docuSignOptions = options.Value;

    public async Task<EnvelopeSummaryDto> CreateEnvelopeAsync(string recipientEmail, string recipientName, CancellationToken cancellationToken = default)
    {
        var envelopesApi = CreateEnvelopesApi();
        var envelopeDefinition = new EnvelopeDefinition
        {
            EmailSubject = docuSignOptions.EmailSubject,
            Status = "created",
            Recipients = new Recipients
            {
                Signers =
                [
                    new Signer
                    {
                        Email = recipientEmail,
                        Name = recipientName,
                        RecipientId = "1",
                        RoutingOrder = "1"
                    }
                ]
            }
        };

        var result = await envelopesApi.CreateEnvelopeAsync(docuSignOptions.AccountId, envelopeDefinition);
        return new EnvelopeSummaryDto(result.EnvelopeId, result.Status, ParseDate(result.StatusDateTime));
    }

    public async Task<EnvelopeSummaryDto> GetEnvelopeStatusAsync(string envelopeId, CancellationToken cancellationToken = default)
    {
        var envelopesApi = CreateEnvelopesApi();
        var envelope = await envelopesApi.GetEnvelopeAsync(docuSignOptions.AccountId, envelopeId);
        return new EnvelopeSummaryDto(envelope.EnvelopeId, envelope.Status, ParseDate(envelope.StatusChangedDateTime));
    }

    public async Task<IReadOnlyCollection<string>> ListEnvelopeRecipientsAsync(string envelopeId, CancellationToken cancellationToken = default)
    {
        var envelopesApi = CreateEnvelopesApi();
        var recipients = await envelopesApi.ListRecipientsAsync(docuSignOptions.AccountId, envelopeId);
        return recipients.Signers?.Select(signer => signer.Email).Where(email => !string.IsNullOrWhiteSpace(email)).ToList() ?? [];
    }

    private EnvelopesApi CreateEnvelopesApi()
    {
        if (string.IsNullOrWhiteSpace(docuSignOptions.AccessToken) || string.IsNullOrWhiteSpace(docuSignOptions.AccountId))
        {
            throw new InvalidOperationException("Configure DocuSign:AccessToken e DocuSign:AccountId para usar a integração DocuSign.");
        }

        var apiClient = new DocuSignClient(docuSignOptions.BasePath);
        apiClient.Configuration.DefaultHeader["Authorization"] = $"Bearer {docuSignOptions.AccessToken}";
        return new EnvelopesApi(apiClient);
    }

    private static DateTimeOffset? ParseDate(string? value)
    {
        return DateTimeOffset.TryParse(value, out var parsed) ? parsed : null;
    }
}
