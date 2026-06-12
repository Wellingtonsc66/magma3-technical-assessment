namespace Magma3.Infrastructure.Options;

public sealed class Force1Options
{
    public const string SectionName = "Force1";

    public string BaseUrl { get; set; } = "https://api.magma-3.com";

    public string Enterprise { get; set; } = string.Empty;

    public string Login { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
