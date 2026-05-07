using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Lessons;

public class LessonUpdateModel
{
    public string Name { get; set; } = default!;

    public string? Description { get; set; }

    public int? Order { get; set; }

    public string ThumbnailUrl { get; set; } = default!;
}

internal sealed class LessonUpdateModelValidator : AbstractValidator<LessonUpdateModel>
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
