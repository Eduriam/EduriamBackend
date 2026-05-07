using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Sections;

public class SectionUpdateModel
{
    public string Name { get; set; } = default!;
    public int? Order { get; set; }
}

internal sealed class SectionUpdateModelValidator : AbstractValidator<SectionUpdateModel>
{
    public SectionUpdateModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Section.NameMaxLength);

        RuleFor(x => x.Order).NotNull();
    }
}
