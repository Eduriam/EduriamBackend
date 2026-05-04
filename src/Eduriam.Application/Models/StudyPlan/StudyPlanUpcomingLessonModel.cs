namespace Eduriam.Application.Models.StudyPlan;

public class StudyPlanUpcomingLessonModel
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string ThumbnailUrl { get; set; } = default!;
    public CourseModel Course { get; set; } = default!;
    public ChapterModel Chapter { get; set; } = default!;

    public class CourseModel
    {
        public int Id { get; set; }
        public string LogoId { get; set; } = default!;
        public string Name { get; set; } = default!;
    }

    public class ChapterModel
    {
        public int Id { get; set; }
        public int Order { get; set; }
    }
}
