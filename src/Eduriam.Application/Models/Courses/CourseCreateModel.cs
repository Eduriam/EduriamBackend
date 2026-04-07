using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Courses;

public class CourseCreateModel
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string ThumbnailUrl { get; set; } = default!;
    public string? Category { get; set; }
    public string? LogoId { get; set; }
    public string? ShortDescription { get; set; }
    public bool Premium { get; set; }
    public IReadOnlyList<int> PrerequisiteCourseIds { get; set; } = [];
    public List<CourseTagInputModel>? Tags { get; set; }
}
