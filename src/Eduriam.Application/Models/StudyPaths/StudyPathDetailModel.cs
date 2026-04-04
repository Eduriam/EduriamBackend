namespace Eduriam.Application.Models.StudyPaths;

public class StudyPathDetailModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
    public IReadOnlyList<StudyPathCourseItemModel> Courses { get; set; } = [];
}
