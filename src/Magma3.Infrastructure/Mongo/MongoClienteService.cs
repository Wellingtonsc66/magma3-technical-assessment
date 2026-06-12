using Magma3.Application.Interfaces;
using Magma3.Domain.Models;
using Magma3.Infrastructure.Options;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Magma3.Infrastructure.Mongo;

public sealed class MongoClienteService : IClienteService
{
    private readonly IMongoCollection<Cliente> clientes;

    public MongoClienteService(IOptions<MongoDbOptions> options)
    {
        var mongoOptions = options.Value;
        var client = new MongoClient(mongoOptions.ConnectionString);
        var database = client.GetDatabase(mongoOptions.DatabaseName);
        clientes = database.GetCollection<Cliente>(mongoOptions.ClientesCollectionName);
    }

    public List<Cliente> ObterTodos()
    {
        return clientes.Find(Builders<Cliente>.Filter.Empty).ToList();
    }

    public void Adicionar(Cliente cliente)
    {
        clientes.InsertOne(cliente);
    }
}
