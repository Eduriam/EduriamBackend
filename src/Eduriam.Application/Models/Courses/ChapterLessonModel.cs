namespace Eduriam.Application.Models.Courses;

public class ChapterLessonModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string ThumbnailUrl { get; set; } = default!;
    public bool Completed { get; set; }
    public bool Upcoming { get; set; }
}
