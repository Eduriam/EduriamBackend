using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Stripe;

namespace Eduriam.Application.Services.Implementations;

public class StripeSubscriptionWebhookService(ISubscriptionService subscriptionService, IOptions<SubscriptionOptions> configuration,
    ILogger<StripeSubscriptionWebhookService> logger) : IStripeSubscriptionWebhookService
{
    private readonly SubscriptionOptions _configuration = configuration.Value;

    public async Task ProcessAsync(string json, string stripeSignature)
    {
        if (string.IsNullOrWhiteSpace(_configuration.WebhookSecret))
            throw new HandledException(ErrorCodes.Subscriptions.StripeWebhookInvalid);

        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        Event stripeEvent;
        try
        {
            stripeEvent = EventUtility.ConstructEvent(json, stripeSignature, _configuration.WebhookSecret);
        }
        catch (StripeException ex)
        {
            logger.LogWarning(ex, "Stripe webhook verification failed");
            throw new HandledException(ErrorCodes.Subscriptions.StripeWebhookInvalid);
        }

        switch (stripeEvent.Type)
        {
            case EventTypes.CustomerSubscriptionCreated:
            case EventTypes.CustomerSubscriptionPaused:
            case EventTypes.CustomerSubscriptionDeleted:
            case EventTypes.CustomerSubscriptionResumed:
                if (stripeEvent.Data.Object is Subscription subscription)
                    await subscriptionService.UpdateStatusAsync(subscription);
                return;

            case EventTypes.CustomerSubscriptionUpdated:
                if (stripeEvent.Data.Object is Subscription updatedSub)
                {
                    // Ignore generic "updated" events emitted during paused-state transitions handled by dedicated pause/resume event types.
                    if (stripeEvent.Data.PreviousAttributes["status"] != "paused")
                        await subscriptionService.UpdateStatusAsync(updatedSub);
                }

                return;

            default:
                return;
        }
    }
}
