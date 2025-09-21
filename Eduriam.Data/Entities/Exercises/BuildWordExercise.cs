namespace Eduriam.Data.Entities.Exercises;

public class BuildWordExercise : Exercise
{
    public string WordL1 { get; set; } = default!;
    public string WordL2 { get; set; } = default!;
    public string[] Letters { get; set; } = default!;
    public string? ImageUrl { get; set; }
    public string? WordL2AudioUrl { get; set; }
}
