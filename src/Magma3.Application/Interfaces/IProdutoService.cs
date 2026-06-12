using Magma3.Domain.Models;

namespace Magma3.Application.Interfaces;

public interface IProdutoService
{
    IReadOnlyCollection<Produto> ObterTodos();

    Produto Adicionar(Produto produto);

    Produto? ObterPorId(int id);
}
