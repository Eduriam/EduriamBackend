using FluentValidation;
namespace Eduriam.Application.Models.StudySessions;

public class AtomProgressCreateModel
{
    public int? AtomId { get; set; }

    public int? Rating { get; set; }
}

internal sealed class AtomProgressCreateModelValidator : AbstractValidator<AtomProgressCreateModel>
{
    public AtomProgressCreateModelValidator()
    {
        RuleFor(x => x.AtomId).NotNull();
        RuleFor(x => x.Rating).NotNull().InclusiveBetween(0, 100);
    }
}
