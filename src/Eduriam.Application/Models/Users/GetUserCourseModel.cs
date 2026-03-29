using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users;

public class GetUserCourseModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string ThumbnailUrl { get; set; } = default!;
    public int UserProgress { get; set; }
    public CourseStudyMode StudyMode { get; set; }
}
