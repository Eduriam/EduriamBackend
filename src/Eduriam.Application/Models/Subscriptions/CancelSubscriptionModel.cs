using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Subscriptions;

public class CancelSubscriptionModel
{
    public string? UnsubscribeReason { get; set;}
}

internal sealed class CancelSubscriptionModelValidator : AbstractValidator<CancelSubscriptionModel>
{
    public CancelSubscriptionModelValidator()
    {
        RuleFor(x => x.UnsubscribeReason)
            .MaximumLength(Subscription.UnsubscribeReasonMaxLength)
            .When(x => x.UnsubscribeReason is not null);
    }
}
