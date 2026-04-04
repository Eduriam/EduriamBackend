namespace Eduriam.Application.Services;

public interface IStripeSubscriptionWebhookService
{
    Task ProcessAsync(string json, string stripeSignature);
}
