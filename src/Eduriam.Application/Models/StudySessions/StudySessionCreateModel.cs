using FluentValidation;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.StudySessions;

public class StudySessionCreateModel
{
    public int? LessonId { get; set; }
    public int? CourseId { get; set; }
    public StudyBlockMode? Mode { get; set; }
}

internal sealed class StudySessionCreateModelValidator : AbstractValidator<StudySessionCreateModel>
{
    public StudySessionCreateModelValidator()
    {
        RuleFor(x => x.Mode).NotNull().IsInEnum();

        RuleFor(x => x)
            .Must(x => x.LessonId is not null || x.CourseId is not null)
            .WithMessage("At least one of LessonId or CourseId must be provided.");
    }
}
