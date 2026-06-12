using Magma3.Application.Interfaces;
using Magma3.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Magma3.Api.Controllers;

[ApiController]
[Route("produtos")]
public sealed class ProdutosController(IProdutoService produtoService) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyCollection<Produto>> Get()
    {
        return Ok(produtoService.ObterTodos());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Produto> GetById(int id)
    {
        var produto = produtoService.ObterPorId(id);
        return produto is null ? NotFound() : Ok(produto);
    }

    [HttpPost]
    public ActionResult<Produto> Post([FromBody] Produto produto)
    {
        if (string.IsNullOrWhiteSpace(produto.Nome))
        {
            return BadRequest("O nome do produto é obrigatório.");
        }

        if (produto.Preco < 0)
        {
            return BadRequest("O preço do produto não pode ser negativo.");
        }

        var criado = produtoService.Adicionar(produto);
        return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado);
    }
}
