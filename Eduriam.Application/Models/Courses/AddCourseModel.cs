using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.Courses;

public class AddCourseModel
{
    public LessonLevel? StartingLevel { get; set; }
    public List<long>? SelectedTopicIds { get; set; }
}