namespace Eduriam.Application.Models.Exercises;

// TODO: Validate

public class ExerciseModel
{
    public int Id { get; set; }
    public string Type { get; set; } = default!;
    public int AtomId { get; set; }
    public bool IsNew { get; set; }
}
