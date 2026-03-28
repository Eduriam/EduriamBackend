using Eduriam.Application.Models.Users;
using FluentValidation;

namespace Eduriam.Application.Validators.Users;

public class ChangeUserCourseModelValidator : AbstractValidator<ChangeUserCourseModel>
{
    public ChangeUserCourseModelValidator()
    {
        RuleFor(x => x.StudyMode)
            .NotNull()
            .IsInEnum();
    }
}
