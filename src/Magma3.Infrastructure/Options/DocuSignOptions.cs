namespace Magma3.Infrastructure.Options;

public sealed class DocuSignOptions
{
    public const string SectionName = "DocuSign";

    public string BasePath { get; set; } = "https://demo.docusign.net/restapi";

    public string AccessToken { get; set; } = string.Empty;

    public string AccountId { get; set; } = string.Empty;

    public string EmailSubject { get; set; } = "Documento para assinatura";
}
