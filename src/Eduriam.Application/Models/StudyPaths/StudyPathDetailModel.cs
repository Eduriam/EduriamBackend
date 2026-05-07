namespace Eduriam.Application.Models.StudyPaths;

public class StudyPathDetailModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string ThumbnailUrl { get; set; } = default!;
    public string? Category { get; set; }
    public string LogoId { get; set; } = default!;
    public string? ShortDescription { get; set; }
    public bool Premium { get; set; }
    public IReadOnlyList<StudyPathProductItemModel> Courses { get; set; } = [];
}
