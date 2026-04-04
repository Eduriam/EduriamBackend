using Eduriam.Application.Models.Feed;
using Eduriam.Data.Enums;
using FluentValidation;

namespace Eduriam.Application.Validators.Feed;

public class FeedReactionPathModelValidator : AbstractValidator<FeedReactionPathModel>
{
    public FeedReactionPathModelValidator()
    {
        RuleFor(x => x.FeedItemId).GreaterThan(0);
        RuleFor(x => x.ReactionId)
            .Must(id => Enum.IsDefined(typeof(FeedReactionType), id))
            .WithMessage("Reaction id is not a valid reaction type.");
    }
}
