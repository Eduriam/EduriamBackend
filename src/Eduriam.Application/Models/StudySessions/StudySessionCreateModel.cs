using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.StudySessions;

public class StudySessionCreateModel
{
    public int? LessonId { get; set; }
    public int? CourseId { get; set; }
    public StudyBlockMode? Mode { get; set; }
}
