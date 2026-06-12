namespace Magma3.Infrastructure.Options;

public sealed class MongoDbOptions
{
    public const string SectionName = "MongoDb";

    public string ConnectionString { get; set; } = "mongodb://localhost:27017";

    public string DatabaseName { get; set; } = "magma3_assessment";

    public string ClientesCollectionName { get; set; } = "clientes";
}
