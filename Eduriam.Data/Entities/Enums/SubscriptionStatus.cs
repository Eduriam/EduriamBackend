using System.Text.Json.Serialization;

namespace Eduriam.Data.Entities.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum SubscriptionStatus
    {
        TRIALING,
        INCOMPLETE,
        INCOMPLETE_EXPIRED,
        ACTIVE,
        PAST_DUE,
        CANCELED,
        SCHEDULED_TO_CANCEL,
        UNPAID,
        PAUSED
    }
}