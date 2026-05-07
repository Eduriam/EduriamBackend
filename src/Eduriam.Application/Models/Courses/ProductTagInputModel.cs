using FluentValidation;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Courses;

public class ProductTagInputModel
{
    public ProductPreferenceDimension Dimension { get; set; }
    public int Value { get; set; }
}

internal sealed class ProductTagInputModelValidator : AbstractValidator<ProductTagInputModel>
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
