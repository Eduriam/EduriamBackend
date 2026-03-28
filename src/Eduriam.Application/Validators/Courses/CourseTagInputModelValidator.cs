using Eduriam.Application.Models.Courses;
using Eduriam.Data.Enums;
using FluentValidation;

namespace Eduriam.Application.Validators.Courses;

public class CourseTagInputModelValidator : AbstractValidator<CourseTagInputModel>
{
    public CourseTagInputModelValidator()
    {
        RuleFor(x => x.Dimension).IsInEnum();
        RuleFor(x => x).Must(HasValidEnumValueForDimension)
            .WithMessage("Tag value is not valid for the selected dimension.");
    }

    private static bool HasValidEnumValueForDimension(CourseTagInputModel x)
    {
        return x.Dimension switch
        {
            CoursePreferenceDimension.CodingExperience => Enum.IsDefined(typeof(CourseCodingExperience), x.Value),
            CoursePreferenceDimension.AreaOfInterest => Enum.IsDefined(typeof(CourseAreaOfInterest), x.Value),
            CoursePreferenceDimension.UserGoal => Enum.IsDefined(typeof(CourseUserGoal), x.Value),
            _ => false
        };
    }
}
