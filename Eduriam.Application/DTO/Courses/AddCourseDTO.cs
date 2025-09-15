using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.DTO.Courses
{
    public class AddCourseDTO
    {
        public LessonLevel? StartingLevel { get; set; }
        public List<long> SelectedTopicIds { get; set; }
    }
}
