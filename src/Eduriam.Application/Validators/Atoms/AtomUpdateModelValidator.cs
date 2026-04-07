using Eduriam.Application.Models.Atoms;
using FluentValidation;

namespace Eduriam.Application.Validators.Atoms;

public class AtomUpdateModelValidator : AbstractValidator<AtomUpdateModel>
{
    public AtomUpdateModelValidator()
    {
        RuleFor(x => x.ObjectiveName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Order).NotNull();
    }
}

