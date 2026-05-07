using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Lessons;

public class LessonCreateModel
{
    public int SectionId { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? BackgroundImageUrl { get; set; }
    public string ThumbnailUrl { get; set; } = default!;
    public int? Order { get; set; }
}

internal sealed class LessonCreateModelValidator : AbstractValidator<LessonCreateModel>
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
