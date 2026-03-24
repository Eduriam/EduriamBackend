namespace Eduriam.Data.Entities;

public class CoursePreferences
{
    public int Id { get; set; }
    public int PreferenceId { get; set; }
    public virtual Preferences Preferences { get; set; } = default!;

    public string? CodingExperience { get; set; }
    public string? AreaOfInterest { get; set; }
    public string? UserGoal { get; set; }
}
