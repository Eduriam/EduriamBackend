using Eduriam.Application.Models.Subscriptions;
using Eduriam.Application.Options;
using Eduriam.Application.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;

namespace Eduriam.Api.Controllers;

public class SubscriptionController(ISubscriptionService subscriptionService, IOptions<SubscriptionOptions> configuration) : BaseApiController
{
    private readonly SubscriptionOptions _configuration = configuration.Value;

    [HttpPost("trial"), Authorize]
    public async Task<ActionResult> StartTrial()
    {
        await subscriptionService.StartTrialAsync();
        return Ok();
    }

    [HttpPost, Authorize]
    public async Task<ActionResult<CreateSubscriptionRespModel>> StartSubscription()
    {
        return Ok(await subscriptionService.StartSubscriptionAsync());
    }

    [HttpDelete("user"), Authorize]
    public async Task<ActionResult<GetSubscriptionModel>> CancelSubscription(CancelSubscriptionModel cancelSubscriptionModel)
    {
        return Ok(await subscriptionService.CancelSubscriptionAsync(cancelSubscriptionModel));
    }

    [HttpGet("user"), Authorize]
    public async Task<ActionResult<GetSubscriptionModel>> GetSubscription()
    {
        return Ok(await subscriptionService.GetSubscriptionAsync());
    }

    [HttpPost("stripe-webhook")]
    public async Task<IActionResult> Webhook()
    {
        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

        try
        {
            var stripeEvent = EventUtility.ConstructEvent(json,
                Request.Headers["Stripe-Signature"], _configuration.WebhookSecret);

            if (stripeEvent.Type == Events.CustomerSubscriptionCreated || stripeEvent.Type == Events.CustomerSubscriptionPaused || stripeEvent.Type == Events.CustomerSubscriptionDeleted || stripeEvent.Type == Events.CustomerSubscriptionResumed)
            {
                var subscription = stripeEvent.Data.Object as Subscription;
                if (subscription != null)
                {
                    await subscriptionService.UpdateStatusAsync(subscription);
                }

            }
            else if (stripeEvent.Type == Events.CustomerSubscriptionUpdated)
            {
                var subscription = stripeEvent.Data.Object as Subscription;
                if (subscription != null && stripeEvent.Data.PreviousAttributes["status"] != "paused")
                {
                    await subscriptionService.UpdateStatusAsync(subscription);
                }

            }

            return Ok();
        }
        catch (StripeException e)
        {
            return BadRequest(e.Message);
        }
    }
}
