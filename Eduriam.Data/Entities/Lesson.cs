namespace Eduriam.Data.Entities;

public class Lesson : EntityBase
{
    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 2000;

    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? BackgroundImageUrl { get; set; }
    public int? Order { get; set; }
    public int SectionId { get; set; }
    public virtual Section Section { get; set; } = default!;
    public virtual ICollection<LessonAtom> LessonAtoms { get; set; } = [];
    public virtual ICollection<UserLesson> UserLessons { get; set; } = [];
}
