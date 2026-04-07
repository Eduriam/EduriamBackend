using Eduriam.Application.Models.Common;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users.Patch;

public class ChangeUserCoursePatchModel
{
    public Optional<CourseStudyMode?> StudyMode { get; set; }
}

