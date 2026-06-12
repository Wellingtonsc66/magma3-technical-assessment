using System.Collections.Concurrent;
using Magma3.Application.Interfaces;
using Magma3.Domain.Models;

namespace Magma3.Application.Services;

public sealed class ProdutoService : IProdutoService
{
    private readonly ConcurrentDictionary<int, Produto> produtos = new();
    private int currentId;

    public IReadOnlyCollection<Produto> ObterTodos()
    {
        return produtos.Values.OrderBy(produto => produto.Id).ToList();
    }

    public Produto Adicionar(Produto produto)
    {
        var id = produto.Id > 0 ? produto.Id : Interlocked.Increment(ref currentId);

        if (id > currentId)
        {
            currentId = id;
        }

        var produtoCriado = new Produto
        {
            Id = id,
            Nome = produto.Nome,
            Preco = produto.Preco
        };

        produtos[id] = produtoCriado;
        return produtoCriado;
    }

    public Produto? ObterPorId(int id)
    {
        produtos.TryGetValue(id, out var produto);
        return produto;
    }
}
