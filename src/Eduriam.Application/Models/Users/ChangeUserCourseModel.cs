using FluentValidation;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users;

public class ChangeUserCourseModel
{
    public CourseStudyMode? StudyMode { get; set; }
}

internal sealed class ChangeUserCourseModelValidator : AbstractValidator<ChangeUserCourseModel>
{
    public ChangeUserCourseModelValidator()
    {
        RuleFor(x => x.StudyMode)
            .NotNull()
            .IsInEnum();
    }
}
