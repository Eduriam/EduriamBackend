using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class Lesson : EntityBase
{
    public int? CmsId { get; set; }
    public bool CmsArchived { get; set; }

    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 2000;
    public const int ThumbnailUrlMaxLength = 2048;

    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string ThumbnailUrl { get; set; } = default!;
    public int Order { get; set; }
    public int SectionId { get; set; }
    public virtual Section Section { get; set; } = default!;
    public virtual ICollection<LessonAtom> LessonAtoms { get; set; } = [];
    public virtual ICollection<UserLesson> UserLessons { get; set; } = [];
}
