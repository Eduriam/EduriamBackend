using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class CoursePreferences
{
    public int Id { get; set; }
    public int PreferenceId { get; set; }
    public virtual Preferences Preferences { get; set; } = default!;

    public CourseCodingExperience? CodingExperience { get; set; }
    public CourseAreaOfInterest? AreaOfInterest { get; set; }
    public CourseUserGoal? UserGoal { get; set; }
}
