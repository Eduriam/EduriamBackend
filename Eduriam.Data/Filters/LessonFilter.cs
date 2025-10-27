using Eduriam.Data.Entities.Enums;

namespace Eduriam.Data.Filters;

public class LessonFilter
{
    public LessonType? Type { get; set; }
    public LessonLevel? Level { get; set; }
    public string? SearchName { get; set; }
}
