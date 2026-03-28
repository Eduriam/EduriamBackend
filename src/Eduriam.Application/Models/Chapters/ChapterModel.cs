namespace Eduriam.Application.Models.Chapters;

public class ChapterModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int CourseId { get; set; }
    public int Order { get; set; }
}
