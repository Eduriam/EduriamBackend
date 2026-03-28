using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users;

public class CoursePreferencesModel
{
    public CourseCodingExperience? CodingExperience { get; set; }
    public CourseAreaOfInterest? AreaOfInterest { get; set; }
    public CourseUserGoal? UserGoal { get; set; }
}
