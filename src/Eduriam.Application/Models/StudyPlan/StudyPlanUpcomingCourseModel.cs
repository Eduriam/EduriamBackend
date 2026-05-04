namespace Eduriam.Application.Models.StudyPlan;

public class StudyPlanUpcomingCourseModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? LogoId { get; set; }
    public string? ThumbnailUrl { get; set; }
}
