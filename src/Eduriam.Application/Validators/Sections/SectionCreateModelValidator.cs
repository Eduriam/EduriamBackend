using Eduriam.Application.Models.Sections;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.Sections;

public class SectionCreateModelValidator : AbstractValidator<SectionCreateModel>
{
    public SectionCreateModelValidator()
    {
        RuleFor(x => x.ChapterId).NotNull();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Section.NameMaxLength);

        RuleFor(x => x.Order).NotNull();
    }
}

