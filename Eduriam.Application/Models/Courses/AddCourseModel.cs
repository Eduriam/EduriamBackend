using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Courses;

public class AddCourseModel
{
    public LessonLevel? StartingLevel { get; set; }
    public List<int>? SelectedTopicIds { get; set; }
}