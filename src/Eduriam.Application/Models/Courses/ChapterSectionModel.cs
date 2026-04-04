namespace Eduriam.Application.Models.Courses;

public class ChapterSectionModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public IReadOnlyList<ChapterLessonModel> Lessons { get; set; } = [];
}
