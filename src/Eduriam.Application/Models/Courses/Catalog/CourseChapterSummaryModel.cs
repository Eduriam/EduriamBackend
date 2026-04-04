namespace Eduriam.Application.Models.Courses.Catalog;

public class CourseChapterSummaryModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public int? UserProgress { get; set; }
}
