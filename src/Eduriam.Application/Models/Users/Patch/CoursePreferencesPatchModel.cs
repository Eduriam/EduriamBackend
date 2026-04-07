using Eduriam.Application.Models.Common;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users.Patch;

public class CoursePreferencesPatchModel
{
    public Optional<CourseCodingExperience?> CodingExperience { get; set; }
    public Optional<CourseAreaOfInterest?> AreaOfInterest { get; set; }
    public Optional<CourseUserGoal?> UserGoal { get; set; }
}

