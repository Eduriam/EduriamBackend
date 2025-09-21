namespace Eduriam.Data.Entities.Relations;

public class UserTopic : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;
    public int TopicId { get; set; }
    public virtual Topic Topic { get; set; } = null!;
    public int LessonsActive { get; set; }
    public bool IsEnabled { get; set; }
}
