using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Chapters;

public class ChapterUpdateModel
{
    public string Name { get; set; } = default!;

    public int? Order { get; set; }
}
