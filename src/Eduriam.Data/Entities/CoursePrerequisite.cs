using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class CoursePrerequisite : EntityBase
{
    public int CourseId { get; set; }
    public virtual Course Course { get; set; } = default!;

    public int PrerequisiteCourseId { get; set; }
    public virtual Course PrerequisiteCourse { get; set; } = default!;
}

