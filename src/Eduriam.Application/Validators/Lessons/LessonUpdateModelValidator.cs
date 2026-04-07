using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.Lessons;

public class LessonUpdateModelValidator : AbstractValidator<LessonUpdateModel>
{
    public LessonUpdateModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Lesson.NameMaxLength);

        RuleFor(x => x.Description)
            .MaximumLength(Lesson.DescriptionMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.Order)
            .NotNull()
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.ThumbnailUrl)
            .MaximumLength(Lesson.ThumbnailUrlMaxLength)
            .NotEmpty()
            .Must(u => Uri.TryCreate(u, UriKind.Absolute, out _));
    }
}

