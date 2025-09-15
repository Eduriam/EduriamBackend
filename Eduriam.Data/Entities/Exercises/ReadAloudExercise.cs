using System.ComponentModel.DataAnnotations;

namespace Eduriam.Data.Entities.Exercises
{
    public class ReadAloudExercise : Exercise
    {
        [Required]
        public string? TextL2 { get; set; }
        public string? ImageUrl { get; set; }
    }
}
