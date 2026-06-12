using Magma3.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Magma3.Api.Controllers;

[ApiController]
[Route("integracoes")]
public sealed class IntegrationsController(
    IGoogleMapsService googleMapsService,
    IDocuSignService docuSignService,
    IMicrosoftGraphService microsoftGraphService) : ControllerBase
{
    [HttpGet("google/geocode")]
    public async Task<IActionResult> Geocode([FromQuery] string address, CancellationToken cancellationToken)
    {
        return Ok(await googleMapsService.GeocodeAddressAsync(address, cancellationToken));
    }

    [HttpGet("google/reverse-geocode")]
    public async Task<IActionResult> ReverseGeocode([FromQuery] double latitude, [FromQuery] double longitude, CancellationToken cancellationToken)
    {
        return Ok(await googleMapsService.ReverseGeocodeAsync(latitude, longitude, cancellationToken));
    }

    [HttpGet("google/first-coordinate")]
    public async Task<IActionResult> FirstCoordinate([FromQuery] string address, CancellationToken cancellationToken)
    {
        var result = await googleMapsService.GetFirstCoordinateAsync(address, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("docusign/envelopes")]
    public async Task<IActionResult> CreateEnvelope([FromBody] CreateEnvelopeRequest request, CancellationToken cancellationToken)
    {
        return Ok(await docuSignService.CreateEnvelopeAsync(request.RecipientEmail, request.RecipientName, cancellationToken));
    }

    [HttpGet("docusign/envelopes/{envelopeId}/status")]
    public async Task<IActionResult> GetEnvelopeStatus(string envelopeId, CancellationToken cancellationToken)
    {
        return Ok(await docuSignService.GetEnvelopeStatusAsync(envelopeId, cancellationToken));
    }

    [HttpGet("docusign/envelopes/{envelopeId}/recipients")]
    public async Task<IActionResult> ListEnvelopeRecipients(string envelopeId, CancellationToken cancellationToken)
    {
        return Ok(await docuSignService.ListEnvelopeRecipientsAsync(envelopeId, cancellationToken));
    }

    [HttpGet("graph/me")]
    public async Task<IActionResult> GetMe(CancellationToken cancellationToken)
    {
        var me = await microsoftGraphService.GetMeAsync(cancellationToken);
        return me is null ? NotFound() : Ok(me);
    }

    [HttpGet("graph/users")]
    public async Task<IActionResult> ListUsers([FromQuery] int top = 10, CancellationToken cancellationToken = default)
    {
        return Ok(await microsoftGraphService.ListUsersAsync(top, cancellationToken));
    }

    [HttpPost("graph/send-mail")]
    public async Task<IActionResult> SendMail([FromBody] SendMailRequest request, CancellationToken cancellationToken)
    {
        await microsoftGraphService.SendMailAsync(request.To, request.Subject, request.Body, cancellationToken);
        return NoContent();
    }

    public sealed record CreateEnvelopeRequest(string RecipientEmail, string RecipientName);

    public sealed record SendMailRequest(string To, string Subject, string Body);
}
