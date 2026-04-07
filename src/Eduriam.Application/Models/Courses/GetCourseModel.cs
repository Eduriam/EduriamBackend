namespace Eduriam.Application.Models.Courses;

public class GetCourseModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string ThumbnailUrl { get; set; } = default!;
    public bool IsEnrolled { get; set; }
    public string? Category { get; set; }
    public string? LogoId { get; set; }
    public string? ShortDescription { get; set; }
    public bool Premium { get; set; }
    public IReadOnlyList<PreRequisiteModel> Prerequisites { get; set; } = [];
}
