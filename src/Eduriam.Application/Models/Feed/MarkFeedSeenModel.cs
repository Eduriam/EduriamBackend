using FluentValidation;
namespace Eduriam.Application.Models.Feed;

public class MarkFeedSeenModel
{
    public IReadOnlyList<int> FeedItemIds { get; set; } = [];
}

internal sealed class MarkFeedSeenModelValidator : AbstractValidator<MarkFeedSeenModel>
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
