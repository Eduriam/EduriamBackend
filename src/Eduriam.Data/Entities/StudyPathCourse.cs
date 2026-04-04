using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class StudyPathCourse : EntityBase
{
    public int StudyPathId { get; set; }
    public virtual StudyPath StudyPath { get; set; } = default!;
    public int CourseId { get; set; }
    public virtual Course Course { get; set; } = default!;
    public int Order { get; set; }
}
