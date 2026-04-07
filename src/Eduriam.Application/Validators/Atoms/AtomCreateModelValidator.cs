using Eduriam.Application.Models.Atoms;
using FluentValidation;

namespace Eduriam.Application.Validators.Atoms;

public class AtomCreateModelValidator : AbstractValidator<AtomCreateModel>
{
    public AtomCreateModelValidator()
    {
        RuleFor(x => x.ObjectiveName)
            .NotEmpty()
            .MaximumLength(200);
    }
}

