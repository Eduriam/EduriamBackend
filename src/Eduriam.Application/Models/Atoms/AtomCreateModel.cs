using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Atoms;

public class AtomCreateModel
{
    public string ObjectiveName { get; set; } = default!;
}

internal sealed class AtomCreateModelValidator : AbstractValidator<AtomCreateModel>
{
    public AtomCreateModelValidator()
    {
        RuleFor(x => x.ObjectiveName)
            .NotEmpty()
            .MaximumLength(Atom.ObjectiveNameMaxLength);
    }
}
