using Eduriam.Application.Models.Chapters;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.Chapters;

public class ChapterCreateModelValidator : AbstractValidator<ChapterCreateModel>
{
    public ChapterCreateModelValidator()
    {
        RuleFor(x => x.CourseId).NotNull();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Chapter.NameMaxLength);

        RuleFor(x => x.Order).NotNull();
    }
}

