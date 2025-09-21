namespace Eduriam.Application.Options;

public class LearningOptions
{
    public const string SectionName = "Learning";

    public long SessionLengthMs { get; set; }
    public double TimeForNewItems {  get; set; }
    public Dictionary<string, int> ExercisesInSession { get; set; } = default!;
    public List<int> LevelThresholds { get; set; } = default!;
    public int CoinsForExercise { get; set; }
    public int XpForExercise { get; set; }
    public int BoostInterval {  get; set; }
    public int BoostRepetitions { get; set; }
    public double BoostEasiness { get; set; }
}
