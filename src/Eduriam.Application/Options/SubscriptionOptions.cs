namespace Eduriam.Application.Options;

public class SubscriptionOptions
{
    public const string SectionName = "Subscription";

    public string StripeApiKey { get; set; } = default!;
    public string WebhookSecret { get; set; } = default!;
    public string PriceId { get; set; } = default!;
    public int TrialDays { get; set; }
}
