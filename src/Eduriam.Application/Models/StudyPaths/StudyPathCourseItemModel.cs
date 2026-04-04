namespace Eduriam.Application.Models.StudyPaths;

public class StudyPathCourseItemModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
}
