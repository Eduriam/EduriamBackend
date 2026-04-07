using Eduriam.Application.Models.Courses.Catalog;
using FluentValidation;

namespace Eduriam.Application.Validators.Courses.Catalog;

public class ProductCatalogGetByIdQueryValidator : AbstractValidator<ProductCatalogGetByIdQuery>
{
    public ProductCatalogGetByIdQueryValidator()
    {
        RuleFor(x => x.Type).NotEmpty().Must(BeKnownCatalogType).WithMessage("Type must be 'course' or 'learning-path'.");
    }

    private static bool BeKnownCatalogType(string type) =>
        string.Equals(type, ProductCatalogJsonTypes.Course, StringComparison.OrdinalIgnoreCase)
        || string.Equals(type, ProductCatalogJsonTypes.StudyPath, StringComparison.OrdinalIgnoreCase);
}
