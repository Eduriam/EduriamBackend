using Eduriam.Data.Enums;

namespace Eduriam.Data.Filters;

public class TopicFilter
{
    public TopicCategory? Category { get; set; }
    public bool? IsFeatured { get; set; }
}
