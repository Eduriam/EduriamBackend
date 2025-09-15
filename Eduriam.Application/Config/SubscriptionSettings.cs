namespace Eduriam.Application.Config
{
    public class SubscriptionSettings
    {
        public string StripeApiKey { get; set; }
        public string WebhookSecret { get; set; }
        public string PriceId { get; set; }
        public int TrialDays { get; set; }
    }
}
