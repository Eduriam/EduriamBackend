using Eduriam.Application.Models.StudySessions;
using FluentValidation;

namespace Eduriam.Application.Validators.StudySessions;

public class StudySessionCreateModelValidator : AbstractValidator<StudySessionCreateModel>
{
    public StudySessionCreateModelValidator()
    {
        RuleFor(x => x.Mode).NotNull().IsInEnum();

        RuleFor(x => x)
            .Must(x => x.LessonId is not null || x.CourseId is not null)
            .WithMessage("At least one of LessonId or CourseId must be provided.");
    }
}

