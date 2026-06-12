using Magma3.Application.Interfaces;
using Magma3.Domain.Models.Force1;
using Microsoft.AspNetCore.Mvc;

namespace Magma3.Api.Controllers;

[ApiController]
[Route("force1")]
public sealed class Force1Controller(IAssetCommunicationService assetCommunicationService) : ControllerBase
{
    [HttpGet("computadores-sem-comunicacao")]
    public async Task<ActionResult<IReadOnlyCollection<ComputadorSemComunicacao>>> GetComputadoresSemComunicacao(
        [FromQuery] int dias = 60,
        CancellationToken cancellationToken = default)
    {
        var computadores = await assetCommunicationService.ObterComputadoresSemComunicacaoAsync(dias, cancellationToken);
        return Ok(computadores);
    }
}
