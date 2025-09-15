using System.ComponentModel.DataAnnotations;

namespace Eduriam.Data.Entities.Exercises
{
    public class TextExercise : Exercise
    {
        [Required]
        public string? TextL1 { get; set; }
        [Required]
        public string? TextL2 { get; set; }
        public string? Explanation { get; set; }
        public string? ImageUrl { get; set; }
        public string? TextL2AudioUrl { get; set; }
    }
}
