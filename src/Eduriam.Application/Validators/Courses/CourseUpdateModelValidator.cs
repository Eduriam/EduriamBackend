using Eduriam.Application.Models.Courses;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.Courses;

public class CourseUpdateModelValidator : AbstractValidator<CourseUpdateModel>
{
    public CourseUpdateModelValidator(IValidator<CourseTagInputModel> tagValidator)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Course.NameMaxLength);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(Course.DescriptionMaxLength);

        RuleFor(x => x.ThumbnailUrl)
            .Must(u => Uri.TryCreate(u, UriKind.Absolute, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.ThumbnailUrl));

        RuleFor(x => x.Category)
            .MaximumLength(Course.CategoryMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Category));

        RuleFor(x => x.LogoId)
            .MaximumLength(Course.LogoIdMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.LogoId));

        RuleFor(x => x.ShortDescription)
            .MaximumLength(Course.ShortDescriptionMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.ShortDescription));

        RuleFor(x => x.PrerequisiteCourseIds)
            .NotNull();

        RuleFor(x => x.PrerequisiteCourseIds)
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Duplicate prerequisite course ids are not allowed.");

        RuleFor(x => x.PrerequisiteCourseIds)
            .Must(ids => ids.All(id => id > 0))
            .When(x => x.PrerequisiteCourseIds is { Count: > 0 })
            .WithMessage("Prerequisite course ids must be positive.");

        When(x => x.Tags is { Count: > 0 }, () =>
        {
            RuleForEach(x => x.Tags!).SetValidator(tagValidator);
        });

        RuleFor(x => x.Tags!)
            .Must(tags => tags.Select(t => (t.Dimension, t.Value)).Distinct().Count() == tags.Count)
            .When(x => x.Tags is { Count: > 0 })
            .WithMessage("Duplicate course tags are not allowed.");
    }
}
