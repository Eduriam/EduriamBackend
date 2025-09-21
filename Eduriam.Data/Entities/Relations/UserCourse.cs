namespace Eduriam.Data.Entities.Relations;

public class UserCourse : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;
    public int CourseId { get; set; }
    public Course Course { get; set; } = default!;
    public int? SelectedLessonId { get; set; }
    public virtual Lesson? SelectedLesson { get; set; }
}
