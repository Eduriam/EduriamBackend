using System.ComponentModel.DataAnnotations;

namespace Eduriam.Data.Entities.Exercises
{
    public class SpeechExercise : Exercise
    {
        [Required]
        public string? AssignmentTopicL2 { get; set; }
        [Required]
        public int TimeMs { get; set; }
        public string[] Questions { get; set; }
    }
}
