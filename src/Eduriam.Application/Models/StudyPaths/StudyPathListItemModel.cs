namespace Eduriam.Application.Models.StudyPaths;

public class StudyPathListItemModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public int CourseCount { get; set; }
    public string? Category { get; set; }
    public string LogoId { get; set; } = default!;
    public string? ShortDescription { get; set; }
    public bool Premium { get; set; }
}
