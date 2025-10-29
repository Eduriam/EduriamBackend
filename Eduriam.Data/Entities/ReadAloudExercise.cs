namespace Eduriam.Data.Entities;

public class ReadAloudExercise : Exercise
{
    public string TextL2 { get; set; } = default!;
    public string? ImageUrl { get; set; }
}
