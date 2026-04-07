using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Lessons;

public class LessonUpdateModel
{
    public string Name { get; set; } = default!;

    public string? Description { get; set; }

    public int? Order { get; set; }

    public string ThumbnailUrl { get; set; } = default!;
}
