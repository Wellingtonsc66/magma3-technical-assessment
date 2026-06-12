using System.Text.Json.Serialization;

namespace Magma3.Domain.Models.Force1;

public class Ativo
{
    public string? Id { get; set; }

    public string? Name { get; set; }

    public string? Type { get; set; }

    [JsonPropertyName("Agent.DataLastCommunication")]
    public DateTimeOffset? AgentDataLastCommunication { get; set; }
}
