using System.ComponentModel.DataAnnotations;

namespace Eduriam.Data.Entities.Exercises
{
    public class RepeatAudioExercise : Exercise
    {
        [Required]
        public string? TextL2 { get; set; }
        [Required]
        public string? AudioUrl { get; set; }
    }
}
