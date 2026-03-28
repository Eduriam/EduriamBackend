using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users;

public class GetUserCourseModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public CourseStudyMode StudyMode { get; set; }
}
