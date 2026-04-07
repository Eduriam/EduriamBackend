using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class UserProduct : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;

    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = default!;

    public int? CourseId { get; set; }
    public virtual Course? Course { get; set; }

    public int? StudyPathId { get; set; }
    public virtual StudyPath? StudyPath { get; set; }

    public CourseStudyMode StudyMode { get; set; } = CourseStudyMode.Learn;
    public DateTime? CompletedAt { get; set; }
}

