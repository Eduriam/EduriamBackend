using Eduriam.Application.Models.Courses;
using Eduriam.Data.Enums;
using FluentValidation;

namespace Eduriam.Application.Validators.Courses;

public class ProductTagInputModelValidator : AbstractValidator<ProductTagInputModel>
{
    public ProductTagInputModelValidator()
    {
        RuleFor(x => x.Dimension).IsInEnum();
        RuleFor(x => x).Must(HasValidEnumValueForDimension)
            .WithMessage("Tag value is not valid for the selected dimension.");
    }

    private static bool HasValidEnumValueForDimension(ProductTagInputModel x)
    {
        return x.Dimension switch
        {
            ProductPreferenceDimension.CodingExperience => Enum.IsDefined(typeof(ProductCodingExperience), x.Value),
            ProductPreferenceDimension.AreaOfInterest => Enum.IsDefined(typeof(ProductAreaOfInterest), x.Value),
            ProductPreferenceDimension.UserGoal => Enum.IsDefined(typeof(ProductUserGoal), x.Value),
            _ => false
        };
    }
}
