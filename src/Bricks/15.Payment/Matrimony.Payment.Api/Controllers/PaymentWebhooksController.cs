using Matrimony.Endpoints.Controllers;
using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Payment.Api.Controllers;

[ApiController]
[Route("api/payments/webhooks")]
[Tags("Payment")]
[AllowAnonymous]
public sealed class PaymentWebhooksController(IPaymentWebhookService webhooks) : ControllerBase
{
    [HttpPost("{provider}")]
    [EndpointSummary("Receives a gateway webhook. The signature is checked before anything changes.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReceiveAsync(string provider, CancellationToken cancellationToken) =>
        await webhooks.ReceiveAsync(provider, await Request.ReadBodyAsync(cancellationToken), Request.ReadWebhookHeaders(), cancellationToken).ToOkOrBadRequestResultAsync();
}
