using Eduriam.Data.Enums;
using Eduriam.Application.Models.Courses;

namespace Eduriam.Application.Models.Users;

public class GetUserCourseModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string ThumbnailUrl { get; set; } = default!;
    public int UserProgress { get; set; }
    public CourseStudyMode StudyMode { get; set; }
    public string? Category { get; set; }
    public string? LogoId { get; set; }
    public string? ShortDescription { get; set; }
    public bool Premium { get; set; }
    public IReadOnlyList<PreRequisiteModel> Prerequisites { get; set; } = [];
}
