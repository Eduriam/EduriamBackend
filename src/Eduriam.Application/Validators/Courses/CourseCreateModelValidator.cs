using Eduriam.Application.Models.Courses;
using FluentValidation;

namespace Eduriam.Application.Validators.Courses;

public class CourseCreateModelValidator : AbstractValidator<CourseCreateModel>
{
    public CourseCreateModelValidator(IValidator<CourseTagInputModel> tagValidator)
    {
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
