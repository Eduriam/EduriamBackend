using System.ComponentModel.DataAnnotations;

namespace Eduriam.Api.Areas.Cms.Models;

public class UpdateExerciseModel
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "EstimatedTimeMs must be a positive number.")]
    public int EstimatedTimeMs { get; set; }
}
