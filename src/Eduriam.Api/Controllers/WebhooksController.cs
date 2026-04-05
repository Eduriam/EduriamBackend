using Eduriam.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

[AllowAnonymous]
[ApiController]
[Route("api/webhooks")]
public class StripeWebhookController(IStripeSubscriptionWebhookService stripeSubscriptionWebhookService) : ControllerBase
{
    [HttpPost("stripe")]
    public async Task<IActionResult> StripeWebhook()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        var signature = Request.Headers["Stripe-Signature"].ToString();
        await stripeSubscriptionWebhookService.ProcessAsync(json, signature);
        return NoContent();
    }
}
