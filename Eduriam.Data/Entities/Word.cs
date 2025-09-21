namespace Eduriam.Data.Entities;

public class Word : LessonItem
{
    public string NameL1 { get; set; } = default!;
    public string NameL2 { get; set; } = default!;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? AudioUrl { get; set; }
    public virtual List<WordExample> Examples { get; set; } = new();
}
