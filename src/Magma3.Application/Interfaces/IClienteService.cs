using Magma3.Domain.Models;

namespace Magma3.Application.Interfaces;

public interface IClienteService
{
    List<Cliente> ObterTodos();

    void Adicionar(Cliente cliente);
}
