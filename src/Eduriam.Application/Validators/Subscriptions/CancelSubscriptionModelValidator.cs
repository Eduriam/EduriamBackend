using Eduriam.Application.Models.Subscriptions;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.Subscriptions;

public class CancelSubscriptionModelValidator : AbstractValidator<CancelSubscriptionModel>
{
    public CancelSubscriptionModelValidator()
    {
        RuleFor(x => x.UnsubscribeReason)
            .MaximumLength(Subscription.UnsubscribeReasonMaxLength)
            .When(x => x.UnsubscribeReason is not null);
    }
}
