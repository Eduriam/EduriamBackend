
namespace Eduriam.Data.Entities;

public class Lesson : EntityBase
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? BackgroundImageUrl {  get; set; }
    public string? Icon { get; set; }
    public int? Order {  get; set; }
    public int CourseId { get; set; }
    public virtual Course Course { get; set; } = default!;

    public virtual ICollection<LessonAtoms> LessonAtoms { get; set; } = [];
    public virtual CourseLevel? CourseLevel { get; set; }
    public virtual ICollection<UserLesson> UserLessons { get; set; } = [];
}
