using Magma3.Application.Services;
using Magma3.Domain.Models;

namespace Magma3.Tests;

public sealed class ProdutoServiceTests
{
    [Fact]
    public void Adicionar_GeraIdQuandoNaoInformado()
    {
        var service = new ProdutoService();

        var produto = service.Adicionar(new Produto { Nome = "Notebook", Preco = 4500m });

        Assert.True(produto.Id > 0);
        Assert.Equal("Notebook", produto.Nome);
        Assert.Equal(4500m, produto.Preco);
    }

    [Fact]
    public void ObterTodos_RetornaProdutosOrdenadosPorId()
    {
        var service = new ProdutoService();

        service.Adicionar(new Produto { Id = 2, Nome = "Mouse", Preco = 80m });
        service.Adicionar(new Produto { Id = 1, Nome = "Teclado", Preco = 120m });

        var ids = service.ObterTodos().Select(produto => produto.Id).ToArray();

        Assert.Equal([1, 2], ids);
    }
}
