using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Exercises;

public class ExerciseCreateModel
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "EstimatedTimeMs must be a positive number.")]
    public int EstimatedTimeMs { get; set; }

    [Required]
    public int? AtomId { get; set; }
}
