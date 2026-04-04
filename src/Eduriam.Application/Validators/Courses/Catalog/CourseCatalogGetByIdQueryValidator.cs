using Eduriam.Application.Models.Courses.Catalog;
using FluentValidation;

namespace Eduriam.Application.Validators.Courses.Catalog;

public class CourseCatalogGetByIdQueryValidator : AbstractValidator<CourseCatalogGetByIdQuery>
{
    public CourseCatalogGetByIdQueryValidator()
    {
        RuleFor(x => x.Type).NotEmpty().Must(BeKnownCatalogType).WithMessage("Type must be 'course' or 'learning-path'.");
    }

    private static bool BeKnownCatalogType(string type) =>
        string.Equals(type, CourseCatalogJsonTypes.Course, StringComparison.OrdinalIgnoreCase)
        || string.Equals(type, CourseCatalogJsonTypes.LearningPath, StringComparison.OrdinalIgnoreCase);
}
