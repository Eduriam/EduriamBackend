using System.ComponentModel.DataAnnotations;

namespace Eduriam.Data.Entities.Exercises;

public class ShortListeningExercise : Exercise
{
    public string? TextL2 { get; set; } = default!;
    public string? TextL2AudioUrl { get; set; } = default!;
}
