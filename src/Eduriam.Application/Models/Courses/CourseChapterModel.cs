namespace Eduriam.Application.Models.Courses;

public class CourseChapterModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public IReadOnlyList<ChapterSectionModel> Sections { get; set; } = [];
}
