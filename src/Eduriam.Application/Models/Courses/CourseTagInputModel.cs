using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Courses;

public class CourseTagInputModel
{
    public CoursePreferenceDimension Dimension { get; set; }
    public int Value { get; set; }
}
