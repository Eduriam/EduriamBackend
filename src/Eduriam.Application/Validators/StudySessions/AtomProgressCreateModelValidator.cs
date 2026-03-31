using Eduriam.Application.Models.StudySessions;
using FluentValidation;

namespace Eduriam.Application.Validators.StudySessions;

public class AtomProgressCreateModelValidator : AbstractValidator<AtomProgressCreateModel>
{
    public AtomProgressCreateModelValidator()
    {
        RuleFor(x => x.AtomId).NotNull();
        RuleFor(x => x.Rating).NotNull().InclusiveBetween(0, 100);
    }
}

