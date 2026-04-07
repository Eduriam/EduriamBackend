using Eduriam.Application.Models.StudyPaths;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.StudyPaths;

public class StudyPathCreateModelValidator : AbstractValidator<StudyPathCreateModel>
{
    public StudyPathCreateModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(StudyPath.NameMaxLength);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(StudyPath.DescriptionMaxLength);

        RuleFor(x => x.ThumbnailUrl)
            .Must(u => Uri.TryCreate(u, UriKind.Absolute, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.ThumbnailUrl));

        RuleFor(x => x.Category)
            .MaximumLength(StudyPath.CategoryMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Category));

        RuleFor(x => x.LogoId)
            .MaximumLength(StudyPath.LogoIdMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.LogoId));

        RuleFor(x => x.ShortDescription)
            .MaximumLength(StudyPath.ShortDescriptionMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.ShortDescription));

        RuleFor(x => x.CourseIds)
            .NotNull();

        RuleFor(x => x.CourseIds)
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Duplicate course ids are not allowed.");
    }
}
