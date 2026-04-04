namespace Eduriam.Application.Models.StudyPaths;

public class StudyPathUpdateModel
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
    public IReadOnlyList<int> CourseIds { get; set; } = [];
}
