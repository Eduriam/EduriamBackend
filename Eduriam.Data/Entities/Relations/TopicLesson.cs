using System.ComponentModel.DataAnnotations.Schema;

namespace Eduriam.Data.Entities.Relations;

public class TopicLesson : EntityBase
{
    public int TopicId { get; set; }
    public virtual Topic Topic { get; set; } = default!;
    public int LessonId { get; set; }
    public virtual Lesson Lesson { get; set; } = default!;
}
