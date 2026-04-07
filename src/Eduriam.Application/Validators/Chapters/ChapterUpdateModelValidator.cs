using Eduriam.Application.Models.Chapters;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.Chapters;

public class ChapterUpdateModelValidator : AbstractValidator<ChapterUpdateModel>
{
    public ChapterUpdateModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Chapter.NameMaxLength);

        RuleFor(x => x.Order).NotNull();
    }
}

