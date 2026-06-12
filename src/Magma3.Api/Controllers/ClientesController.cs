using Magma3.Application.Interfaces;
using Magma3.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Magma3.Api.Controllers;

[ApiController]
[Route("clientes")]
public sealed class ClientesController(IClienteService clienteService) : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Cliente>> Get()
    {
        return Ok(clienteService.ObterTodos());
    }

    [HttpPost]
    public IActionResult Post([FromBody] Cliente cliente)
    {
        if (string.IsNullOrWhiteSpace(cliente.Nome) || string.IsNullOrWhiteSpace(cliente.Email))
        {
            return BadRequest("Nome e e-mail são obrigatórios.");
        }

        clienteService.Adicionar(cliente);
        return Created("/clientes", cliente);
    }
}
