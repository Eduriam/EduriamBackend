namespace Eduriam.Application.Models.Lessons;

public class LessonModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string ThumbnailUrl { get; set; } = default!;
    public int? Order { get; set; }
    public int SectionId { get; set; }
}
