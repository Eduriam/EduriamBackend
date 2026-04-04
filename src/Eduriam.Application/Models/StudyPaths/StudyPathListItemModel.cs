namespace Eduriam.Application.Models.StudyPaths;

public class StudyPathListItemModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public int CourseCount { get; set; }
}
