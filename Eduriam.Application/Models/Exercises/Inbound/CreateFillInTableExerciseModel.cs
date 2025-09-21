using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Exercises.Inbound;

public class CreateFillInTableExerciseModel : CreateExerciseModel
{
    [Required]
    public string Question { get; set; } = default!;
    public string[][]? TableRows { get; set; }
    public int[][]? BlankCellCoords { get; set; }
}