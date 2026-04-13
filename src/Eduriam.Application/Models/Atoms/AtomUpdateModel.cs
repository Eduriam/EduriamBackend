using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Atoms;

public class AtomUpdateModel
{
    public string ObjectiveName { get; set; } = default!;
    public int? Order { get; set; }
}

internal sealed class AtomUpdateModelValidator : AbstractValidator<AtomUpdateModel>
{
    public AtomUpdateModelValidator()
    {
        RuleFor(x => x.ObjectiveName)
            .NotEmpty()
            .MaximumLength(Atom.ObjectiveNameMaxLength);

        RuleFor(x => x.Order).NotNull();
    }
}
