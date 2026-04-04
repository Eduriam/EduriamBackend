using Eduriam.Application.Models.Feed;
using FluentValidation;

namespace Eduriam.Application.Validators.Feed;

public class MarkFeedSeenModelValidator : AbstractValidator<MarkFeedSeenModel>
{
    public MarkFeedSeenModelValidator()
    {
        RuleFor(x => x.FeedItemIds)
            .NotNull()
            .Must(ids => ids.Count > 0)
            .WithMessage("At least one feed item id is required.");

        RuleForEach(x => x.FeedItemIds)
            .GreaterThan(0);
    }
}
