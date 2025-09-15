using System.ComponentModel.DataAnnotations;

namespace Eduriam.Data.Entities.Exercises
{
    public class ShortListeningExercise : Exercise
    {
        [Required]
        public string? TextL2 { get; set; }
        [Required]
        public string? TextL2AudioUrl { get; set; }
    }
}
