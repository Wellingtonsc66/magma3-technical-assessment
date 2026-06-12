using Azure.Identity;
using Magma3.Application.Interfaces;
using Magma3.Domain.Models.Integrations;
using Magma3.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Users.Item.SendMail;

namespace Magma3.Infrastructure.Integrations;

public sealed class MicrosoftGraphService(IOptions<MicrosoftGraphOptions> options) : IMicrosoftGraphService
{
    private readonly MicrosoftGraphOptions graphOptions = options.Value;

    public async Task<GraphUserSummary?> GetMeAsync(CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var me = await client.Me.GetAsync(cancellationToken: cancellationToken);
        return me is null ? null : MapUser(me);
    }

    public async Task<IReadOnlyCollection<GraphUserSummary>> ListUsersAsync(int top = 10, CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var users = await client.Users.GetAsync(requestConfiguration =>
        {
            requestConfiguration.QueryParameters.Top = top;
            requestConfiguration.QueryParameters.Select = ["id", "displayName", "mail", "userPrincipalName"];
        }, cancellationToken);

        return users?.Value?.Select(MapUser).ToList() ?? [];
    }

    public async Task SendMailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(graphOptions.SenderUserId))
        {
            throw new InvalidOperationException("Configure MicrosoftGraph:SenderUserId para enviar e-mail via Microsoft Graph.");
        }

        var client = CreateClient();
        var requestBody = new SendMailPostRequestBody
        {
            Message = new Message
            {
                Subject = subject,
                Body = new ItemBody
                {
                    ContentType = BodyType.Text,
                    Content = body
                },
                ToRecipients =
                [
                    new Recipient
                    {
                        EmailAddress = new EmailAddress { Address = to }
                    }
                ]
            },
            SaveToSentItems = true
        };

        await client.Users[graphOptions.SenderUserId].SendMail.PostAsync(requestBody, cancellationToken: cancellationToken);
    }

    private GraphServiceClient CreateClient()
    {
        if (string.IsNullOrWhiteSpace(graphOptions.TenantId) || string.IsNullOrWhiteSpace(graphOptions.ClientId) || string.IsNullOrWhiteSpace(graphOptions.ClientSecret))
        {
            throw new InvalidOperationException("Configure MicrosoftGraph:TenantId, MicrosoftGraph:ClientId e MicrosoftGraph:ClientSecret para usar Microsoft Graph.");
        }

        var credential = new ClientSecretCredential(graphOptions.TenantId, graphOptions.ClientId, graphOptions.ClientSecret);
        return new GraphServiceClient(credential, ["https://graph.microsoft.com/.default"]);
    }

    private static GraphUserSummary MapUser(User user)
    {
        return new GraphUserSummary(user.Id, user.DisplayName, user.Mail, user.UserPrincipalName);
    }
}
