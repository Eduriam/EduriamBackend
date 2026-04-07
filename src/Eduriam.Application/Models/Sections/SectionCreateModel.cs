using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Sections;

public class SectionCreateModel
{
    public int? ChapterId { get; set; }

    public string Name { get; set; } = default!;

    public int? Order { get; set; }
}
