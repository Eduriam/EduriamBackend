using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.Lessons;

public class LessonCreateModelValidator : AbstractValidator<LessonCreateModel>
{
    public LessonCreateModelValidator()
    {
        RuleFor(x => x.SectionId)
            .NotNull();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Lesson.NameMaxLength);

        RuleFor(x => x.Description)
            .MaximumLength(Lesson.DescriptionMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.BackgroundImageUrl)
            .Must(u => Uri.TryCreate(u, UriKind.Absolute, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.BackgroundImageUrl));

        RuleFor(x => x.ThumbnailUrl)
            .NotEmpty()
            .MaximumLength(Lesson.ThumbnailUrlMaxLength)
            .Must(u => Uri.TryCreate(u, UriKind.Absolute, out _));

        RuleFor(x => x.Order)
            .GreaterThanOrEqualTo(0)
            .When(x => x.Order.HasValue);
    }
}

