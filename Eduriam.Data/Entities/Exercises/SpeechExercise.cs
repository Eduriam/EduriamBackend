namespace Eduriam.Data.Entities.Exercises;

public class SpeechExercise : Exercise
{
    public string? AssignmentTopicL2 { get; set; } = default!;
    public int TimeMs { get; set; }
    public string[] Questions { get; set; } = default!;
}
