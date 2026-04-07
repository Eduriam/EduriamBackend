using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Sections;

public class SectionUpdateModel
{
    public string Name { get; set; } = default!;

    public int? Order { get; set; }
}
