using Eduriam.Application.Models.Sections;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.Sections;

public class SectionUpdateModelValidator : AbstractValidator<SectionUpdateModel>
{
    public SectionUpdateModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Section.NameMaxLength);

        RuleFor(x => x.Order).NotNull();
    }
}

