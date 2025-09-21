namespace Eduriam.Data.Entities.Enums;

public enum SubscriptionStatus
{
    Trialing,
    Incomplete,
    IncompleteExpired,
    Active,
    PastDue,
    Canceled,
    ScheduledToCancel,
    Unpaid,
    Paused
}