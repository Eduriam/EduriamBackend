using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class UserCourse : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;
    public int CourseId { get; set; }
    public virtual Course Course { get; set; } = default!;
    public CourseStudyMode StudyMode { get; set; } = CourseStudyMode.Learn;
    public DateTime? CompletedAt { get; set; }
}
