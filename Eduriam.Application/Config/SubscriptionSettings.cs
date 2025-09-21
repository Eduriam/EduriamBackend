namespace Eduriam.Application.Config;

public class SubscriptionSettings
{
    public string StripeApiKey { get; set; } = default!;
    public string WebhookSecret { get; set; } = default!;
    public string PriceId { get; set; } = default!;
    public int TrialDays { get; set; }
}
