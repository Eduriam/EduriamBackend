using FluentValidation;
using Eduriam.Data.Enums;
namespace Eduriam.Application.Models.Feed;

public class FeedReactionPathModel
{
    public int FeedItemId { get; set; }
    public int ReactionId { get; set; }
}

internal sealed class FeedReactionPathModelValidator : AbstractValidator<FeedReactionPathModel>
{
    public FeedReactionPathModelValidator()
    {
        RuleFor(x => x.FeedItemId).GreaterThan(0);
        RuleFor(x => x.ReactionId)
            .Must(id => Enum.IsDefined(typeof(FeedReactionType), id))
            .WithMessage("Reaction id is not a valid reaction type.");
    }
}
