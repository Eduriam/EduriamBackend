using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Chapters;

public class ChapterCreateModel
{
    public int? CourseId { get; set; }

    public string Name { get; set; } = default!;

    public int? Order { get; set; }
}
