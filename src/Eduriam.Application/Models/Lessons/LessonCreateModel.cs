using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Lessons;

public class LessonCreateModel
{
    public int? SectionId { get; set; }

    public string Name { get; set; } = default!;

    public string? Description { get; set; }

    public string? BackgroundImageUrl { get; set; }

    public string ThumbnailUrl { get; set; } = default!;

    public int? Order { get; set; }
}
